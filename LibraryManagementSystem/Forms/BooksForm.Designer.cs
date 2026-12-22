namespace LibraryManagementSystem.Forms
{
    partial class BooksForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblBookCount = new System.Windows.Forms.Label();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.grpBookDetails = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.picCover = new System.Windows.Forms.PictureBox();
            this.lblCover = new System.Windows.Forms.Label();
            this.lblAvailableHint = new System.Windows.Forms.Label();
            this.pnlAvailability = new System.Windows.Forms.Panel();
            this.txtAvailableCopies = new System.Windows.Forms.TextBox();
            this.lblAvailableCopies = new System.Windows.Forms.Label();
            this.nudTotalCopies = new System.Windows.Forms.NumericUpDown();
            this.lblTotalCopies = new System.Windows.Forms.Label();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEditingState = new System.Windows.Forms.Label();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.colCover = new System.Windows.Forms.DataGridViewImageColumn();
            this.colBookId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalCopies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailableCopies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSearch.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            this.grpBookDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotalCopies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSearch
            //
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.pnlSearch.Controls.Add(this.lblBookCount);
            this.pnlSearch.Controls.Add(this.btnShowAll);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1060, 72);
            this.pnlSearch.TabIndex = 0;
            //
            // lblBookCount
            //
            this.lblBookCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBookCount.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblBookCount.Location = new System.Drawing.Point(834, 26);
            this.lblBookCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookCount.Name = "lblBookCount";
            this.lblBookCount.Size = new System.Drawing.Size(202, 21);
            this.lblBookCount.TabIndex = 4;
            this.lblBookCount.Text = "0 titles";
            this.lblBookCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnShowAll
            //
            this.btnShowAll.Location = new System.Drawing.Point(659, 18);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(90, 36);
            this.btnShowAll.TabIndex = 3;
            this.btnShowAll.Text = "Show all";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            //
            // btnSearch
            //
            this.btnSearch.Location = new System.Drawing.Point(559, 18);
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 36);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(244, 23);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.AccessibleName = "Search books";
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(304, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(71, 19);
            this.lblSearch.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(45, 15);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Catalogue";
            //
            // pnlEditor
            //
            this.pnlEditor.Controls.Add(this.grpBookDetails);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEditor.Location = new System.Drawing.Point(700, 72);
            this.pnlEditor.BackColor = System.Drawing.Color.FromArgb(23, 29, 36);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Padding = new System.Windows.Forms.Padding(12, 0, 12, 12);
            this.pnlEditor.Size = new System.Drawing.Size(360, 588);
            this.pnlEditor.TabIndex = 2;
            //
            // grpBookDetails
            //
            this.grpBookDetails.Controls.Add(this.btnClear);
            this.grpBookDetails.Controls.Add(this.btnDelete);
            this.grpBookDetails.Controls.Add(this.btnUpdate);
            this.grpBookDetails.Controls.Add(this.btnAdd);
            this.grpBookDetails.Controls.Add(this.btnRemoveImage);
            this.grpBookDetails.Controls.Add(this.btnBrowseImage);
            this.grpBookDetails.Controls.Add(this.picCover);
            this.grpBookDetails.Controls.Add(this.lblCover);
            this.grpBookDetails.Controls.Add(this.lblAvailableHint);
            this.grpBookDetails.Controls.Add(this.pnlAvailability);
            this.grpBookDetails.Controls.Add(this.txtAvailableCopies);
            this.grpBookDetails.Controls.Add(this.lblAvailableCopies);
            this.grpBookDetails.Controls.Add(this.nudTotalCopies);
            this.grpBookDetails.Controls.Add(this.lblTotalCopies);
            this.grpBookDetails.Controls.Add(this.nudYear);
            this.grpBookDetails.Controls.Add(this.lblYear);
            this.grpBookDetails.Controls.Add(this.txtCategory);
            this.grpBookDetails.Controls.Add(this.lblCategory);
            this.grpBookDetails.Controls.Add(this.txtAuthor);
            this.grpBookDetails.Controls.Add(this.lblAuthor);
            this.grpBookDetails.Controls.Add(this.txtTitle);
            this.grpBookDetails.Controls.Add(this.lblTitle);
            this.grpBookDetails.Controls.Add(this.lblEditingState);
            this.grpBookDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBookDetails.Location = new System.Drawing.Point(12, 0);
            this.grpBookDetails.Name = "grpBookDetails";
            this.grpBookDetails.Size = new System.Drawing.Size(336, 576);
            this.grpBookDetails.TabIndex = 0;
            this.grpBookDetails.TabStop = false;
            this.grpBookDetails.AccessibleName = "Book details";
            //
            // btnClear
            //
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClear.Location = new System.Drawing.Point(172, 528);
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(148, 36);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "Clear form";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnDelete
            //
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.ForeColor = System.Drawing.Color.Firebrick;
            this.btnDelete.Location = new System.Drawing.Point(14, 528);
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(148, 36);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Text = "Delete selected";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdate.Location = new System.Drawing.Point(172, 486);
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(148, 36);
            this.btnUpdate.TabIndex = 19;
            this.btnUpdate.Text = "Update selected";
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(14, 486);
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(148, 36);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Add book";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnRemoveImage
            //
            this.btnRemoveImage.Location = new System.Drawing.Point(154, 371);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(166, 36);
            this.btnRemoveImage.TabIndex = 17;
            this.btnRemoveImage.Text = "Remove picture";
            this.btnRemoveImage.UseVisualStyleBackColor = true;
            this.btnRemoveImage.Click += new System.EventHandler(this.btnRemoveImage_Click);
            //
            // btnBrowseImage
            //
            this.btnBrowseImage.Location = new System.Drawing.Point(154, 327);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(166, 36);
            this.btnBrowseImage.TabIndex = 16;
            this.btnBrowseImage.Text = "Choose picture...";
            this.btnBrowseImage.UseVisualStyleBackColor = true;
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);
            //
            // picCover
            //
            this.picCover.BackColor = System.Drawing.Color.FromArgb(32, 40, 49);
            this.picCover.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picCover.Location = new System.Drawing.Point(14, 327);
            this.picCover.AccessibleName = "Book cover preview";
            this.picCover.Name = "picCover";
            this.picCover.Size = new System.Drawing.Size(120, 92);
            this.picCover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCover.TabIndex = 15;
            this.picCover.TabStop = false;
            //
            // lblCover
            //
            this.lblCover.AutoSize = true;
            this.lblCover.Location = new System.Drawing.Point(14, 304);
            this.lblCover.Name = "lblCover";
            this.lblCover.Size = new System.Drawing.Size(74, 15);
            this.lblCover.TabIndex = 14;
            this.lblCover.Text = "Cover image";
            //
            // lblAvailableHint
            //
            this.lblAvailableHint.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblAvailableHint.Location = new System.Drawing.Point(142, 268);
            this.lblAvailableHint.Name = "lblAvailableHint";
            this.lblAvailableHint.Size = new System.Drawing.Size(178, 19);
            this.lblAvailableHint.TabIndex = 13;
            this.lblAvailableHint.Text = "Total minus active loans";
            //
            // pnlAvailability
            //
            this.pnlAvailability.AccessibleName = "Share of copies on the shelf";
            this.pnlAvailability.Location = new System.Drawing.Point(145, 289);
            this.pnlAvailability.Name = "pnlAvailability";
            this.pnlAvailability.Size = new System.Drawing.Size(174, 7);
            this.pnlAvailability.TabStop = false;
            this.pnlAvailability.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvailability_Paint);
            //
            // txtAvailableCopies
            //
            this.txtAvailableCopies.Location = new System.Drawing.Point(14, 270);
            this.txtAvailableCopies.AccessibleName = "Available copies";
            this.txtAvailableCopies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvailableCopies.Name = "txtAvailableCopies";
            this.txtAvailableCopies.ReadOnly = true;
            this.txtAvailableCopies.Size = new System.Drawing.Size(120, 23);
            this.txtAvailableCopies.TabIndex = 12;
            this.txtAvailableCopies.TabStop = false;
            //
            // lblAvailableCopies
            //
            this.lblAvailableCopies.AutoSize = true;
            this.lblAvailableCopies.Location = new System.Drawing.Point(14, 252);
            this.lblAvailableCopies.Name = "lblAvailableCopies";
            this.lblAvailableCopies.Size = new System.Drawing.Size(98, 15);
            this.lblAvailableCopies.TabIndex = 11;
            this.lblAvailableCopies.Text = "Available copies:";
            //
            // nudTotalCopies
            //
            this.nudTotalCopies.Location = new System.Drawing.Point(160, 220);
            this.nudTotalCopies.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudTotalCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTotalCopies.AccessibleName = "Total copies";
            this.nudTotalCopies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudTotalCopies.Name = "nudTotalCopies";
            this.nudTotalCopies.Size = new System.Drawing.Size(120, 23);
            this.nudTotalCopies.TabIndex = 10;
            this.nudTotalCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTotalCopies.ValueChanged += new System.EventHandler(this.EditorChanged);
            //
            // lblTotalCopies
            //
            this.lblTotalCopies.AutoSize = true;
            this.lblTotalCopies.Location = new System.Drawing.Point(160, 202);
            this.lblTotalCopies.Name = "lblTotalCopies";
            this.lblTotalCopies.Size = new System.Drawing.Size(75, 15);
            this.lblTotalCopies.TabIndex = 9;
            this.lblTotalCopies.Text = "Total copies:";
            //
            // nudYear
            //
            this.nudYear.Location = new System.Drawing.Point(14, 220);
            this.nudYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudYear.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudYear.AccessibleName = "Publication year";
            this.nudYear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(120, 23);
            this.nudYear.TabIndex = 8;
            this.nudYear.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.nudYear.ValueChanged += new System.EventHandler(this.EditorChanged);
            //
            // lblYear
            //
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(14, 202);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(32, 15);
            this.lblYear.TabIndex = 7;
            this.lblYear.Text = "Year:";
            //
            // txtCategory
            //
            this.txtCategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCategory.Location = new System.Drawing.Point(14, 170);
            this.txtCategory.MaxLength = 80;
            this.txtCategory.AccessibleName = "Category";
            this.txtCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(306, 23);
            this.txtCategory.TabIndex = 6;
            this.txtCategory.TextChanged += new System.EventHandler(this.EditorChanged);
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(14, 152);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(58, 15);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Category:";
            //
            // txtAuthor
            //
            this.txtAuthor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAuthor.Location = new System.Drawing.Point(14, 120);
            this.txtAuthor.MaxLength = 150;
            this.txtAuthor.AccessibleName = "Author";
            this.txtAuthor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(306, 23);
            this.txtAuthor.TabIndex = 4;
            this.txtAuthor.TextChanged += new System.EventHandler(this.EditorChanged);
            //
            // lblAuthor
            //
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(14, 102);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(47, 15);
            this.lblAuthor.TabIndex = 3;
            this.lblAuthor.Text = "Author:";
            //
            // txtTitle
            //
            this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitle.Location = new System.Drawing.Point(14, 70);
            this.txtTitle.MaxLength = 200;
            this.txtTitle.AccessibleName = "Title";
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(306, 23);
            this.txtTitle.TabIndex = 2;
            this.txtTitle.TextChanged += new System.EventHandler(this.EditorChanged);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(14, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(32, 15);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Title:";
            //
            // lblEditingState
            //
            this.lblEditingState.AutoSize = false;
            this.lblEditingState.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditingState.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblEditingState.Location = new System.Drawing.Point(10, 14);
            this.lblEditingState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEditingState.AutoEllipsis = true;
            this.lblEditingState.Name = "lblEditingState";
            this.lblEditingState.Size = new System.Drawing.Size(315, 32);
            this.lblEditingState.TabIndex = 0;
            this.lblEditingState.Text = "Adding a new book";
            //
            // dgvBooks
            //
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.AllowUserToResizeRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.BackgroundColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBookId,
            this.colTitle,
            this.colAuthor,
            this.colCategory,
            this.colYear,
            this.colTotalCopies,
            this.colAvailableCopies,
            this.colCover});
            this.dgvBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBooks.Location = new System.Drawing.Point(0, 72);
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.AccessibleName = "Books";
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.RowHeadersWidth = 82;
            this.dgvBooks.RowTemplate.Height = 25;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(700, 588);
            this.dgvBooks.TabIndex = 1;
            this.dgvBooks.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvBooks_CellFormatting);
            this.dgvBooks.SelectionChanged += new System.EventHandler(this.dgvBooks_SelectionChanged);
            //
            // colBookId
            //
            this.colCover.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCover.HeaderText = "";
            this.colCover.Name = "colCover";
            this.colCover.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.colCover.ReadOnly = true;
            this.colCover.Width = 52;
            this.colBookId.DataPropertyName = "BookId";
            this.colBookId.FillWeight = 7F;
            this.colBookId.HeaderText = "ID";
            this.colBookId.MinimumWidth = 10;
            this.colBookId.Name = "colBookId";
            this.colBookId.ReadOnly = true;
            //
            // colTitle
            //
            this.colTitle.DataPropertyName = "Title";
            this.colTitle.FillWeight = 30F;
            this.colTitle.HeaderText = "Title";
            this.colTitle.MinimumWidth = 10;
            this.colTitle.Name = "colTitle";
            this.colTitle.ReadOnly = true;
            //
            // colAuthor
            //
            this.colAuthor.DataPropertyName = "Author";
            this.colAuthor.FillWeight = 22F;
            this.colAuthor.HeaderText = "Author";
            this.colAuthor.MinimumWidth = 10;
            this.colAuthor.Name = "colAuthor";
            this.colAuthor.ReadOnly = true;
            //
            // colCategory
            //
            this.colCategory.DataPropertyName = "Category";
            this.colCategory.FillWeight = 17F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 10;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            //
            // colYear
            //
            this.colYear.DataPropertyName = "Year";
            this.colYear.FillWeight = 8F;
            this.colYear.HeaderText = "Year";
            this.colYear.MinimumWidth = 10;
            this.colYear.Name = "colYear";
            this.colYear.ReadOnly = true;
            //
            // colTotalCopies
            //
            this.colTotalCopies.DataPropertyName = "TotalCopies";
            this.colTotalCopies.FillWeight = 8F;
            this.colTotalCopies.HeaderText = "Total";
            this.colTotalCopies.MinimumWidth = 10;
            this.colTotalCopies.Name = "colTotalCopies";
            this.colTotalCopies.ReadOnly = true;
            //
            // colAvailableCopies
            //
            this.colAvailableCopies.DataPropertyName = "AvailableCopies";
            this.colAvailableCopies.FillWeight = 13F;
            this.colAvailableCopies.HeaderText = "Available";
            this.colAvailableCopies.MinimumWidth = 10;
            this.colAvailableCopies.Name = "colAvailableCopies";
            this.colAvailableCopies.ReadOnly = true;
            //
            // BooksForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 660);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.pnlEditor);
            this.Controls.Add(this.pnlSearch);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "BooksForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Books";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BooksForm_FormClosing);
            this.Load += new System.EventHandler(this.BooksForm_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.grpBookDetails.ResumeLayout(false);
            this.grpBookDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotalCopies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Label lblBookCount;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Panel grpBookDetails;
        private System.Windows.Forms.Label lblEditingState;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.Label lblTotalCopies;
        private System.Windows.Forms.NumericUpDown nudTotalCopies;
        private System.Windows.Forms.Label lblAvailableCopies;
        private System.Windows.Forms.TextBox txtAvailableCopies;
        private System.Windows.Forms.Label lblAvailableHint;
        private System.Windows.Forms.Panel pnlAvailability;
        private System.Windows.Forms.Label lblCover;
        private System.Windows.Forms.PictureBox picCover;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Button btnRemoveImage;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.DataGridViewImageColumn colCover;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuthor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalCopies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailableCopies;
    }
}
