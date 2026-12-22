namespace LibraryManagementSystem.Forms
{
    partial class BorrowReturnForm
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
            System.Windows.Forms.DataGridViewCellStyle dateCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dueDateCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle returnDateCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle feeCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlBorrow = new System.Windows.Forms.Panel();
            this.grpBorrow = new System.Windows.Forms.Panel();
            this.lblMember = new System.Windows.Forms.Label();
            this.cmbMember = new System.Windows.Forms.ComboBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.cmbBook = new System.Windows.Forms.ComboBox();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblBorrowHint = new System.Windows.Forms.Label();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.pnlFind = new System.Windows.Forms.Panel();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtFindLoan = new System.Windows.Forms.TextBox();
            this.btnClearFind = new System.Windows.Forms.Button();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.chkShowReturned = new System.Windows.Forms.CheckBox();
            this.lblLoanCount = new System.Windows.Forms.Label();
            this.dgvLoans = new System.Windows.Forms.DataGridView();
            this.colLoanId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLateFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBorrow.SuspendLayout();
            this.grpBorrow.SuspendLayout();
            this.pnlFind.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.lblDesk = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // pnlBorrow
            //
            this.pnlBorrow.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.pnlBorrow.Controls.Add(this.grpBorrow);
            this.pnlBorrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBorrow.Location = new System.Drawing.Point(0, 0);
            this.pnlBorrow.Name = "pnlBorrow";
            this.pnlBorrow.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlBorrow.Size = new System.Drawing.Size(1060, 162);
            this.pnlBorrow.TabIndex = 0;
            //
            // grpBorrow
            //
            this.lblDesk.Location = new System.Drawing.Point(10, 1);
            this.lblDesk.Size = new System.Drawing.Size(285, 35);
            this.lblDesk.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesk.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblDesk.Text = "Lending desk";
            this.lblDesk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDesk.Name = "lblDesk";
            this.grpBorrow.Controls.Add(this.lblDesk);
            this.grpBorrow.Controls.Add(this.btnBorrow);
            this.grpBorrow.Controls.Add(this.lblBorrowHint);
            this.grpBorrow.Controls.Add(this.dtpDueDate);
            this.grpBorrow.Controls.Add(this.lblDueDate);
            this.grpBorrow.Controls.Add(this.cmbBook);
            this.grpBorrow.Controls.Add(this.lblBook);
            this.grpBorrow.Controls.Add(this.cmbMember);
            this.grpBorrow.Controls.Add(this.lblMember);
            this.grpBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBorrow.Location = new System.Drawing.Point(12, 8);
            this.grpBorrow.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.grpBorrow.Name = "grpBorrow";
            this.grpBorrow.Size = new System.Drawing.Size(1036, 146);
            this.grpBorrow.TabIndex = 0;
            this.grpBorrow.TabStop = false;
            this.grpBorrow.AccessibleName = "Borrow a book";
            //
            // lblMember
            //
            this.lblMember.AutoSize = true;
            this.lblMember.Location = new System.Drawing.Point(14, 45);
            this.lblMember.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMember.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(53, 15);
            this.lblMember.TabIndex = 0;
            this.lblMember.Text = "Member";
            //
            // cmbMember
            //
            this.cmbMember.DisplayMember = "DisplayText";
            this.cmbMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMember.Location = new System.Drawing.Point(14, 68);
            this.cmbMember.AccessibleName = "Member";
            this.cmbMember.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMember.ForeColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.cmbMember.Name = "cmbMember";
            this.cmbMember.SelectedIndexChanged += new System.EventHandler(this.cmbBorrow_SelectionChanged);
            this.cmbMember.Size = new System.Drawing.Size(300, 23);
            this.cmbMember.TabIndex = 1;
            //
            // lblBook
            //
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(330, 45);
            this.lblBook.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBook.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(134, 15);
            this.lblBook.TabIndex = 2;
            this.lblBook.Text = "Available book";
            //
            // cmbBook
            //
            this.cmbBook.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBook.DisplayMember = "DisplayText";
            this.cmbBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBook.Location = new System.Drawing.Point(330, 68);
            this.cmbBook.AccessibleName = "Book with available copies";
            this.cmbBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBook.ForeColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.cmbBook.Name = "cmbBook";
            this.cmbBook.SelectedIndexChanged += new System.EventHandler(this.cmbBorrow_SelectionChanged);
            this.cmbBook.Size = new System.Drawing.Size(500, 23);
            this.cmbBook.TabIndex = 3;
            //
            // lblDueDate
            //
            this.lblDueDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Location = new System.Drawing.Point(860, 45);
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(57, 15);
            this.lblDueDate.TabIndex = 4;
            this.lblDueDate.Text = "Due date:";
            //
            // dtpDueDate
            //
            this.dtpDueDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDueDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDueDate.Location = new System.Drawing.Point(860, 68);
            this.dtpDueDate.AccessibleName = "Due date";
            this.dtpDueDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.ForeColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(160, 23);
            this.dtpDueDate.TabIndex = 5;
            //
            // lblBorrowHint
            //
            this.lblBorrowHint.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblBorrowHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBorrowHint.Location = new System.Drawing.Point(14, 107);
            this.lblBorrowHint.Name = "lblBorrowHint";
            this.lblBorrowHint.Size = new System.Drawing.Size(815, 36);
            this.lblBorrowHint.TabIndex = 6;
            this.lblBorrowHint.Text = "Choose a member, book and due date. Select an open loan to return it.";
            //
            // btnBorrow
            //
            this.btnBorrow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.Location = new System.Drawing.Point(860, 102);
            this.btnBorrow.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(160, 38);
            this.btnBorrow.TabIndex = 7;
            this.btnBorrow.Text = "Borrow this book";
            this.btnBorrow.UseVisualStyleBackColor = false;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            //
            // pnlFind
            //
            this.pnlFind.BackColor = System.Drawing.Color.FromArgb(23, 29, 36);
            this.pnlFind.Controls.Add(this.lblFind);
            this.pnlFind.Controls.Add(this.txtFindLoan);
            this.pnlFind.Controls.Add(this.btnClearFind);
            this.pnlFind.Controls.Add(this.chkShowReturned);
            this.pnlFind.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFind.Location = new System.Drawing.Point(0, 162);
            this.pnlFind.Name = "pnlFind";
            this.pnlFind.Size = new System.Drawing.Size(1060, 56);
            this.pnlFind.TabIndex = 1;
            //
            // lblFind
            //
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(21, 19);
            this.lblFind.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFind.Name = "lblFind";
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "&Find loan, title or member";
            //
            // txtFindLoan
            //
            this.txtFindLoan.AccessibleName = "Find by loan ID, title or member";
            this.txtFindLoan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFindLoan.Location = new System.Drawing.Point(214, 15);
            this.txtFindLoan.MaxLength = 200;
            this.txtFindLoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFindLoan.Name = "txtFindLoan";
            this.txtFindLoan.Size = new System.Drawing.Size(492, 23);
            this.txtFindLoan.TabIndex = 1;
            this.txtFindLoan.TextChanged += new System.EventHandler(this.txtFindLoan_TextChanged);
            //
            // btnClearFind
            //
            this.btnClearFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFind.Enabled = false;
            this.btnClearFind.Location = new System.Drawing.Point(716, 11);
            this.btnClearFind.Name = "btnClearFind";
            this.btnClearFind.Size = new System.Drawing.Size(100, 34);
            this.btnClearFind.TabIndex = 2;
            this.btnClearFind.Text = "Clear filter";
            this.btnClearFind.UseVisualStyleBackColor = true;
            this.btnClearFind.Click += new System.EventHandler(this.btnClearFind_Click);
            //
            // pnlActions
            //
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(23, 29, 36);
            this.pnlActions.Controls.Add(this.lblLoanCount);
            this.pnlActions.Controls.Add(this.btnRefresh);
            this.pnlActions.Controls.Add(this.btnReturn);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(0, 596);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1060, 64);
            this.pnlActions.TabIndex = 3;
            //
            // btnReturn
            //
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(22, 12);
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(190, 40);
            this.btnReturn.TabIndex = 0;
            this.btnReturn.Text = "Return selected book";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(222, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // chkShowReturned
            //
            this.chkShowReturned.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowReturned.AutoSize = true;
            this.chkShowReturned.Location = new System.Drawing.Point(840, 18);
            this.chkShowReturned.Name = "chkShowReturned";
            this.chkShowReturned.Size = new System.Drawing.Size(179, 19);
            this.chkShowReturned.TabIndex = 3;
            this.chkShowReturned.Text = "Show returned loans as well";
            this.chkShowReturned.UseVisualStyleBackColor = true;
            this.chkShowReturned.CheckedChanged += new System.EventHandler(this.chkShowReturned_CheckedChanged);
            //
            // lblLoanCount
            //
            this.lblLoanCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoanCount.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblLoanCount.Location = new System.Drawing.Point(824, 22);
            this.lblLoanCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoanCount.Name = "lblLoanCount";
            this.lblLoanCount.Size = new System.Drawing.Size(210, 18);
            this.lblLoanCount.TabIndex = 3;
            this.lblLoanCount.Text = "0 loan(s)";
            this.lblLoanCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dgvLoans
            //
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.AllowUserToDeleteRows = false;
            this.dgvLoans.AllowUserToResizeRows = false;
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.BackgroundColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoanId,
            this.colBookTitle,
            this.colMemberName,
            this.colLoanDate,
            this.colDueDate,
            this.colReturnDate,
            this.colStatus,
            this.colLateFee});
            this.dgvLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoans.Location = new System.Drawing.Point(0, 218);
            this.dgvLoans.MultiSelect = false;
            this.dgvLoans.AccessibleName = "Loan status and fees";
            this.dgvLoans.Name = "dgvLoans";
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.RowHeadersVisible = false;
            this.dgvLoans.RowTemplate.Height = 25;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoans.Size = new System.Drawing.Size(1060, 378);
            this.dgvLoans.TabIndex = 2;
            this.dgvLoans.SelectionChanged += new System.EventHandler(this.dgvLoans_SelectionChanged);
            //
            // colLoanId
            //
            this.colLoanId.DataPropertyName = "LoanId";
            this.colLoanId.FillWeight = 6F;
            this.colLoanId.HeaderText = "Loan";
            this.colLoanId.MinimumWidth = 58;
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.ReadOnly = true;
            //
            // colBookTitle
            //
            this.colBookTitle.DataPropertyName = "BookDisplay";
            this.colBookTitle.FillWeight = 24F;
            this.colBookTitle.HeaderText = "Book";
            this.colBookTitle.Name = "colBookTitle";
            this.colBookTitle.ReadOnly = true;
            //
            // colMemberName
            //
            this.colMemberName.DataPropertyName = "MemberDisplay";
            this.colMemberName.FillWeight = 16F;
            this.colMemberName.HeaderText = "Member";
            this.colMemberName.Name = "colMemberName";
            this.colMemberName.ReadOnly = true;
            //
            // colLoanDate
            //
            dateCellStyle.Format = "yyyy-MM-dd";
            this.colLoanDate.DataPropertyName = "LoanDate";
            this.colLoanDate.DefaultCellStyle = dateCellStyle;
            this.colLoanDate.FillWeight = 11F;
            this.colLoanDate.HeaderText = "Borrowed";
            this.colLoanDate.Name = "colLoanDate";
            this.colLoanDate.ReadOnly = true;
            //
            // colDueDate
            //
            dueDateCellStyle.Format = "yyyy-MM-dd";
            this.colDueDate.DataPropertyName = "DueDate";
            this.colDueDate.DefaultCellStyle = dueDateCellStyle;
            this.colDueDate.FillWeight = 11F;
            this.colDueDate.HeaderText = "Due";
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            //
            // colReturnDate
            //
            returnDateCellStyle.Format = "yyyy-MM-dd";
            returnDateCellStyle.NullValue = "still out";
            this.colReturnDate.DataPropertyName = "ReturnDate";
            this.colReturnDate.DefaultCellStyle = returnDateCellStyle;
            this.colReturnDate.FillWeight = 11F;
            this.colReturnDate.HeaderText = "Returned";
            this.colReturnDate.Name = "colReturnDate";
            this.colReturnDate.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 13F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // colLateFee
            //
            feeCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            feeCellStyle.Format = "N2";
            this.colLateFee.DataPropertyName = "DisplayFee";
            this.colLateFee.DefaultCellStyle = feeCellStyle;
            this.colLateFee.FillWeight = 8F;
            this.colLateFee.HeaderText = "Fee (TL)";
            this.colLateFee.MinimumWidth = 86;
            this.colLateFee.Name = "colLateFee";
            this.colLateFee.ReadOnly = true;
            //
            // BorrowReturnForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 660);
            this.Controls.Add(this.dgvLoans);
            this.Controls.Add(this.pnlFind);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlBorrow);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "BorrowReturnForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Borrow and return";
            this.Load += new System.EventHandler(this.BorrowReturnForm_Load);
            this.pnlBorrow.ResumeLayout(false);
            this.grpBorrow.ResumeLayout(false);
            this.grpBorrow.PerformLayout();
            this.pnlFind.ResumeLayout(false);
            this.pnlFind.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBorrow;
        private System.Windows.Forms.Panel grpBorrow;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.ComboBox cmbMember;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbBook;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblBorrowHint;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Panel pnlFind;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtFindLoan;
        private System.Windows.Forms.Button btnClearFind;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.CheckBox chkShowReturned;
        private System.Windows.Forms.Label lblDesk;
        private System.Windows.Forms.Label lblLoanCount;
        private System.Windows.Forms.DataGridView dgvLoans;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReturnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLateFee;
    }
}
