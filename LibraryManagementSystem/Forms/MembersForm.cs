using System;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// The members screen: list, search, add, update and delete the people
    /// who borrow books. Everything typed here is checked before it is
    /// allowed into the database.
    /// </summary>
    public partial class MembersForm : Form
    {
        // The member clicked in the grid. Null means nothing is selected, so
        // the form is in "add a new member" mode.
        private Member selectedMember;
        private bool loadingMembers;
        private bool fillingEditor;
        private bool unsaved;
        private DateTime initialJoinDate;

        public MembersForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
            pnlSearch.Paint += LibraryArt.Header;
            LibraryStyle.Action(btnSearch, true);
        }

        private void MembersForm_Load(object sender, EventArgs e)
        {
            // The columns are already set up in the designer.
            GridStyle.Apply(dgvMembers);

            LoadMembers();
        }

        // ----------------------------------------------------------------
        //  Showing the list
        // ----------------------------------------------------------------

        private void LoadMembers(bool search = false)
        {
            loadingMembers = true;
            try
            {
                if (!search)
                {
                    txtSearch.Clear();
                }
                dgvMembers.DataSource = search ? DbHelper.SearchMembers(txtSearch.Text) : DbHelper.GetAllMembers();
                int count = dgvMembers.Rows.Count;
                lblMemberCount.Text = search && count == 0 ? "No matches. Try Show all." :
                    count + (count == 1 ? " member" : " members") + (search ? " found" : " registered");
            }
            catch (Exception ex)
            {
                dgvMembers.DataSource = null;
                lblMemberCount.Text = "Member list unavailable";
                ShowDatabaseError(ex);
            }
            finally
            {
                ClearForm();
                loadingMembers = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMembers(true);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadMembers(true);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingMembers)
            {
                return;
            }
            if (dgvMembers.SelectedRows.Count == 0)
            {
                if (selectedMember != null)
                {
                    ClearForm();
                }
                return;
            }

            Member member = dgvMembers.SelectedRows[0].DataBoundItem as Member;
            if (member != null && member != selectedMember)
            {
                ShowMemberInEditor(member);
            }
        }

        private void ShowMemberInEditor(Member member)
        {
            if (member.JoinDate < dtpJoinDate.MinDate || member.JoinDate > dtpJoinDate.MaxDate)
            {
                ClearForm();
                Warn("The join date cannot be displayed. Ask the administrator to check the record.", dgvMembers);
                return;
            }
            fillingEditor = true;
            selectedMember = member;
            inputErrors.Clear();

            txtFullName.Text = member.FullName;
            txtEmail.Text = member.Email;
            txtPhone.Text = member.Phone;
            txtAddress.Text = member.Address;
            dtpJoinDate.Value = member.JoinDate;

            fillingEditor = false;
            UpdateEditorState();
        }

        private void EditorChanged(object sender, EventArgs e)
        {
            if (!fillingEditor)
            {
                // Clear a warning as soon as the field is corrected.
                if ((sender == txtEmail && Validation.IsValidEmail(txtEmail.Text)) ||
                    (sender == txtPhone && Validation.IsValidPhone(txtPhone.Text)))
                {
                    inputErrors.SetError((Control)sender, "");
                }
                UpdateEditorState();
            }
        }

        private void ContactValidated(object sender, EventArgs e)
        {
            if (sender == txtEmail)
            {
                inputErrors.SetError(txtEmail, txtEmail.TextLength == 0 || Validation.IsValidEmail(txtEmail.Text)
                    ? "" : "Enter an email with a name and domain.");
            }
            else if (sender == txtPhone)
            {
                inputErrors.SetError(txtPhone, txtPhone.TextLength == 0 || Validation.IsValidPhone(txtPhone.Text)
                    ? "" : "Enter 10 to 15 digits without spaces.");
            }
        }

        private void UpdateEditorState()
        {
            // Keep a draft until it is saved, restored to its original values or discarded.
            bool editing = selectedMember != null;
            if (editing)
            {
                unsaved = txtFullName.Text != selectedMember.FullName || txtEmail.Text != selectedMember.Email ||
                    txtPhone.Text != selectedMember.Phone || txtAddress.Text != selectedMember.Address ||
                    dtpJoinDate.Value.Date != selectedMember.JoinDate.Date;
            }
            else
            {
                unsaved = txtFullName.TextLength > 0 || txtEmail.TextLength > 0 || txtPhone.TextLength > 0 ||
                    txtAddress.TextLength > 0 || dtpJoinDate.Value.Date != initialJoinDate;
            }
            dgvMembers.Enabled = txtSearch.Enabled = btnShowAll.Enabled = btnSearch.Enabled = !unsaved;
            LibraryStyle.Action(btnAdd, !editing);
            LibraryStyle.Action(btnUpdate, editing);
            btnDelete.Enabled = editing && !unsaved;
            btnClear.Text = unsaved ? "Discard changes" : "Clear form";
            string mode = editing ? "Editing member #" + selectedMember.Id : "Adding a new member";
            lblEditingState.Text = mode + (unsaved ? " (unsaved)" : "");
        }

        private void MembersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (unsaved && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = !UserMessages.ConfirmDiscard(this);
            }
        }

        // ----------------------------------------------------------------
        //  Add, update, delete
        // ----------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsEditorValid())
            {
                return;
            }

            try
            {
                Member member = new Member();
                CopyEditorInto(member);

                DbHelper.InsertMember(member);
                MessageBox.Show("The member was added.", "Members",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMembers();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMember == null)
            {
                MessageBox.Show("Click the member you want to change in the list first.",
                    "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!IsEditorValid())
            {
                return;
            }

            try
            {
                Member member = new Member();
                member.Id = selectedMember.Id;
                CopyEditorInto(member);

                DbHelper.UpdateMember(member, selectedMember);
                MessageBox.Show("The member was updated.", "Members",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMembers();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMember == null)
            {
                MessageBox.Show("Click the member you want to delete in the list first.",
                    "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Same two-step guard as the books screen, so the user gets a
                // sentence they can act on instead of a foreign key error.
                int booksOut = DbHelper.GetActiveLoanCountForMember(selectedMember.Id);
                if (booksOut > 0)
                {
                    MessageBox.Show("Return all books borrowed by " + selectedMember.FullName +
                        " before deleting this member. Open loans: " + booksOut + ".",
                        "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int loansEver = DbHelper.GetLoanCountForMember(selectedMember.Id);
                if (loansEver > 0)
                {
                    MessageBox.Show("Keep " + selectedMember.FullName + " to preserve their loan history. " +
                        "Completed loans: " + loansEver + ".", "Cannot delete",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Delete member " + selectedMember.DisplayText + "?", "Confirm delete",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                DbHelper.DeleteMember(selectedMember.Id, selectedMember);
                MessageBox.Show("The member was deleted.", "Members",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMembers();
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
            txtFullName.Focus();
        }

        // ----------------------------------------------------------------
        //  Validation
        // ----------------------------------------------------------------

        /// <summary>
        /// Blocks anything that is not a digit as it is typed, so the phone
        /// box can never hold letters in the first place. Control keys such as
        /// Backspace still have to be let through, or a typo could not be
        /// corrected.
        /// </summary>
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        private bool IsEditorValid()
        {
            if (!Validation.IsFilled(txtFullName.Text))
            {
                Warn("Please type the full name.", txtFullName);
                return false;
            }

            if (!Validation.IsFilled(txtEmail.Text))
            {
                Warn("Please type the e-mail address.", txtEmail);
                return false;
            }

            if (!Validation.IsValidEmail(txtEmail.Text))
            {
                Warn("That e-mail address does not look right. It should look like " +
                     "reader@example.invalid.", txtEmail);
                return false;
            }

            if (!Validation.IsFilled(txtPhone.Text))
            {
                Warn("Please type the phone number.", txtPhone);
                return false;
            }

            if (!Validation.IsDigitsOnly(txtPhone.Text))
            {
                Warn("The phone number may only contain digits, with no spaces, " +
                     "brackets or plus sign.", txtPhone);
                return false;
            }

            if (!Validation.IsValidPhone(txtPhone.Text))
            {
                Warn("The phone number must be between 10 and 15 digits long.", txtPhone);
                return false;
            }

            if (dtpJoinDate.Value.Date > DateTime.Today)
            {
                Warn("The join date cannot be in the future.", dtpJoinDate);
                return false;
            }

            return true;
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            fillingEditor = true;
            selectedMember = null;
            inputErrors.Clear();

            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            initialJoinDate = DateTime.Today;
            dtpJoinDate.Value = initialJoinDate;

            dgvMembers.ClearSelection();
            fillingEditor = false;
            UpdateEditorState();
        }

        private void CopyEditorInto(Member member)
        {
            member.FullName = txtFullName.Text.Trim();
            member.Email = txtEmail.Text.Trim();
            member.Phone = txtPhone.Text.Trim();
            member.Address = txtAddress.Text.Trim();
            member.JoinDate = dtpJoinDate.Value.Date;
        }

        private static void Warn(string message, Control focusOn)
        {
            MessageBox.Show(message, "Check what you typed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusOn.Focus();
        }

        private static void ShowDatabaseError(Exception ex)
        {
            UserMessages.DatabaseError(ex, "The member list could not be read or changed.");
        }
    }
}
