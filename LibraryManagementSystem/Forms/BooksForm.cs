using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// The catalogue screen: list, search, add, update and delete books,
    /// including the cover picture.
    /// </summary>
    public partial class BooksForm : Form
    {
        // The book clicked in the grid. Null means nothing is selected, so
        // the form is in "add a new book" mode.
        private readonly Dictionary<int, Bitmap> thumbnails = new Dictionary<int, Bitmap>();
        private Book selectedBook;

        // Browsing only previews a bitmap. A new file is saved with the book.
        private string pendingCoverPath = string.Empty;
        private bool newCover;
        private bool loadingBooks;
        private bool fillingEditor;
        private bool unsaved;
        private decimal initialYear;
        private int previewAvailable;

        public BooksForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
            pnlSearch.Paint += LibraryArt.Header;
            picCover.Paint += LibraryArt.EmptyCover;
            LibraryStyle.Action(btnSearch, true);
            Disposed += delegate { ReleaseCover(); ReleaseThumbnails(); };
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            // The columns are already set up in the designer, so the grid
            // must not invent its own from the Book properties.
            GridStyle.Apply(dgvBooks);
            colCover.DisplayIndex = 0;
            colCover.DefaultCellStyle.NullValue = null;
            dgvBooks.RowTemplate.MinimumHeight = 68;

            LoadBooks();
        }

        // ----------------------------------------------------------------
        //  Showing the list
        // ----------------------------------------------------------------

        private void LoadBooks(bool search = false)
        {
            loadingBooks = true;
            ReleaseThumbnails();
            try
            {
                if (!search)
                {
                    txtSearch.Clear();
                }
                dgvBooks.DataSource = search ? DbHelper.SearchBooks(txtSearch.Text) : DbHelper.GetAllBooks();
                int count = dgvBooks.Rows.Count;
                lblBookCount.Text = search && count == 0 ? "No matches. Try Show all." :
                    count + (count == 1 ? " title" : " titles") + (search ? " found" : " in the catalogue");
            }
            catch (Exception ex)
            {
                dgvBooks.DataSource = null;
                lblBookCount.Text = "Catalogue unavailable";
                ShowDatabaseError(ex);
            }
            finally
            {
                ClearForm();
                loadingBooks = false;
            }
        }

        // Decode covers only when their rows become visible. Reuse the small images while scrolling.
        private void dgvBooks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCover.Index) return;
            Book book = dgvBooks.Rows[e.RowIndex].DataBoundItem as Book;
            if (book == null) return;
            if (!thumbnails.ContainsKey(book.BookId))
                thumbnails[book.BookId] = ImageStore.Thumbnail(book.CoverImagePath, 84);
            e.Value = thumbnails[book.BookId];
            e.FormattingApplied = true;
        }

        private void ReleaseThumbnails()
        {
            foreach (Bitmap image in thumbnails.Values)
                if (image != null) image.Dispose();
            thumbnails.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(true);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Stops the beep Windows makes for an unhandled Enter.
                e.SuppressKeyPress = true;
                LoadBooks(true);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        /// <summary>
        /// Follow both keyboard and mouse selection, including a cleared selection.
        /// </summary>
        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingBooks)
            {
                return;
            }

            if (dgvBooks.SelectedRows.Count == 0)
            {
                if (selectedBook != null)
                {
                    ClearForm();
                }
                return;
            }
            Book book = dgvBooks.SelectedRows[0].DataBoundItem as Book;
            if (book != null && book != selectedBook)
            {
                ShowBookInEditor(book);
            }
        }

        private void ShowBookInEditor(Book book)
        {
            fillingEditor = true;
            selectedBook = book;

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtCategory.Text = book.Category;
            nudYear.Value = Clamp(nudYear, book.Year);
            nudTotalCopies.Value = Clamp(nudTotalCopies, book.TotalCopies);

            newCover = false;
            pendingCoverPath = book.CoverImagePath;
            ShowCover(pendingCoverPath);

            fillingEditor = false;
            UpdateEditorState();
        }

        private void EditorChanged(object sender, EventArgs e)
        {
            if (!fillingEditor)
            {
                UpdateEditorState();
            }
        }

        private void UpdateEditorState()
        {
            // Changing rows or searching would replace the draft. Let the user save,
            // undo the edits or explicitly discard them before browsing again.
            bool editing = selectedBook != null;
            if (editing)
            {
                unsaved = txtTitle.Text != selectedBook.Title || txtAuthor.Text != selectedBook.Author ||
                    txtCategory.Text != selectedBook.Category || nudYear.Value != Clamp(nudYear, selectedBook.Year) ||
                    nudTotalCopies.Value != Clamp(nudTotalCopies, selectedBook.TotalCopies) ||
                    newCover || pendingCoverPath != selectedBook.CoverImagePath;
            }
            else
            {
                unsaved = txtTitle.TextLength > 0 || txtAuthor.TextLength > 0 || txtCategory.TextLength > 0 ||
                    nudYear.Value != initialYear || nudTotalCopies.Value != nudTotalCopies.Minimum || newCover;
            }

            dgvBooks.Enabled = txtSearch.Enabled = btnShowAll.Enabled = btnSearch.Enabled = !unsaved;
            LibraryStyle.Action(btnAdd, !editing);
            LibraryStyle.Action(btnUpdate, editing);
            btnDelete.Enabled = editing && !unsaved;
            btnRemoveImage.Enabled = newCover || !string.IsNullOrEmpty(pendingCoverPath);
            btnClear.Text = unsaved ? "Discard changes" : "Clear form";
            string mode = editing ? "Editing book #" + selectedBook.BookId : "Adding a new book";
            lblEditingState.Text = mode + (unsaved ? " (unsaved)" : "");
            UpdateAvailabilityPreview();
        }

        private void UpdateAvailabilityPreview()
        {
            // This is a preview only. DbHelper counts current loans again when saving.
            int onLoan = selectedBook == null ? 0 : selectedBook.TotalCopies - selectedBook.AvailableCopies;
            int total = (int)nudTotalCopies.Value;
            previewAvailable = total - onLoan;
            bool valid = previewAvailable >= 0;
            txtAvailableCopies.Text = valid ? previewAvailable.ToString() : "Check total";
            lblAvailableHint.Text = valid ? onLoan + " on loan" : "Minimum total is " + onLoan;
            lblAvailableHint.ForeColor = SystemInformation.HighContrast ? SystemColors.ControlText : valid ? LibraryStyle.Muted : LibraryStyle.Red;
            pnlAvailability.AccessibleDescription = valid ? previewAvailable + " of " + total + " available" : lblAvailableHint.Text;
            pnlAvailability.Invalidate();
        }

        private void pnlAvailability_Paint(object sender, PaintEventArgs e)
        {
            int total = (int)nudTotalCopies.Value;
            if (total <= 0)
            {
                return;
            }
            int width = pnlAvailability.ClientSize.Width * Math.Max(0, previewAvailable) / total;
            e.Graphics.Clear(SystemInformation.HighContrast ? SystemColors.Window : LibraryStyle.Line);
            using (Brush fill = new SolidBrush(SystemInformation.HighContrast ? SystemColors.Highlight : LibraryStyle.Gold))
            {
                e.Graphics.FillRectangle(fill, 0, 0, width, pnlAvailability.ClientSize.Height);
            }
        }

        private void BooksForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (unsaved && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = !UserMessages.ConfirmDiscard(this);
            }
        }

        // ----------------------------------------------------------------
        //  The cover picture
        // ----------------------------------------------------------------

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a cover picture";
                dialog.Filter = ImageStore.FILE_DIALOG_FILTER;

                try
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    Image preview = ImageStore.ReadPicture(dialog.FileName);
                    ReleaseCover();
                    picCover.Image = preview;
                    newCover = true;
                    lblCover.Text = "Cover image (preview)";
                    UpdateEditorState();
                }
                catch (Exception)
                {
                    MessageBox.Show("Choose a readable JPG, PNG, BMP or GIF up to 8 MB and 16 megapixels. " +
                        "Each side must be at most 8192 pixels.", "Cover image",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            newCover = false;
            pendingCoverPath = string.Empty;
            ShowCover(pendingCoverPath);
            UpdateEditorState();
        }

        private void ReleaseCover()
        {
            Image previous = picCover.Image;
            picCover.Image = null;
            if (previous != null)
            {
                previous.Dispose();
            }
        }

        private void ShowCover(string relativePath)
        {
            ReleaseCover();
            lblCover.Text = "Cover image";

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            try
            {
                Image cover = ImageStore.LoadImage(relativePath);
                if (cover == null)
                {
                    // Say so on the label instead of a message box, otherwise
                    // clicking down the list would pop up dialog after dialog.
                    lblCover.Text = "Cover image (file is missing)";
                    return;
                }
                picCover.Image = cover;
            }
            catch (Exception)
            {
                lblCover.Text = "Cover image (file could not be read)";
            }
        }

        // ----------------------------------------------------------------
        //  Add, update, delete
        // ----------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SaveBook(false);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Click the book you want to change in the list first.",
                    "Books", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveBook(true);
        }

        private void SaveBook(bool updating)
        {
            if (!IsEditorValid())
            {
                return;
            }

            Book book = new Book();
            CopyEditorInto(book);
            if (newCover)
            {
                try
                {
                    book.CoverImagePath = ImageStore.SaveCover(picCover.Image);
                }
                catch (Exception)
                {
                    MessageBox.Show("The cover could not be saved. Check write access to Images and free disk space.",
                        "Cover image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                if (updating)
                {
                    book.BookId = selectedBook.BookId;
                    DbHelper.UpdateBook(book, selectedBook);
                }
                else
                {
                    DbHelper.InsertBook(book);
                }
            }
            catch (Exception ex)
            {
                if (newCover)
                {
                    try
                    {
                        ImageStore.DiscardNewCover(book.CoverImagePath);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("An unused copy of the picture may remain in Images.", "Cover image",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                ShowDatabaseError(ex);
                return;
            }

            MessageBox.Show(updating ? "The book was updated." : "The book was added.",
                "Books", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBooks();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Click the book you want to delete in the list first.",
                    "Books", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Two different reasons, two different messages, so the user
                // is never shown a raw database error.
                int copiesOut = DbHelper.GetActiveLoanCountForBook(selectedBook.BookId);
                if (copiesOut > 0)
                {
                    MessageBox.Show("Return all copies of \"" + selectedBook.Title + "\" before deleting it. " +
                        "Copies still on loan: " + copiesOut + ".",
                        "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int loansEver = DbHelper.GetLoanCountForBook(selectedBook.BookId);
                if (loansEver > 0)
                {
                    MessageBox.Show("Keep \"" + selectedBook.Title + "\" to preserve its loan history. " +
                        "Completed loans: " + loansEver + ".", "Cannot delete",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Delete book #" + selectedBook.BookId + " \"" + selectedBook.Title + "\"?", "Confirm delete",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                DbHelper.DeleteBook(selectedBook.BookId, selectedBook);
                MessageBox.Show("The book was deleted.", "Books",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadBooks();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (unsaved && !UserMessages.ConfirmDiscard(this))
            {
                return;
            }
            ClearForm();
            txtTitle.Focus();
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            fillingEditor = true;
            selectedBook = null;
            newCover = false;
            pendingCoverPath = string.Empty;

            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            initialYear = Clamp(nudYear, DateTime.Today.Year);
            nudYear.Value = initialYear;
            nudTotalCopies.Value = nudTotalCopies.Minimum;

            ShowCover(pendingCoverPath);
            dgvBooks.ClearSelection();

            fillingEditor = false;
            UpdateEditorState();
        }

        private bool IsEditorValid()
        {
            if (!Validation.IsFilled(txtTitle.Text))
            {
                Warn("Please type the title.", txtTitle);
                return false;
            }

            if (!Validation.IsFilled(txtAuthor.Text))
            {
                Warn("Please type the author.", txtAuthor);
                return false;
            }

            if (!Validation.IsFilled(txtCategory.Text))
            {
                Warn("Please type the category.", txtCategory);
                return false;
            }

            return true;
        }

        private void CopyEditorInto(Book book)
        {
            book.Title = txtTitle.Text.Trim();
            book.Author = txtAuthor.Text.Trim();
            book.Category = txtCategory.Text.Trim();
            book.Year = (int)nudYear.Value;
            book.TotalCopies = (int)nudTotalCopies.Value;
            book.CoverImagePath = pendingCoverPath;
        }

        /// <summary>
        /// Keeps a value inside what the NumericUpDown allows, so an odd
        /// number in the database cannot crash the form.
        /// </summary>
        private static decimal Clamp(NumericUpDown control, int value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }
            if (value > control.Maximum)
            {
                return control.Maximum;
            }
            return value;
        }

        private static void Warn(string message, Control focusOn)
        {
            MessageBox.Show(message, "Missing information",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusOn.Focus();
        }

        private static void ShowDatabaseError(Exception ex)
        {
            UserMessages.DatabaseError(ex, "The catalogue could not be read or changed.");
        }
    }
}
