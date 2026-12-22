namespace LibraryManagementSystem.Forms
{
    partial class ReportsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.grpColumns = new System.Windows.Forms.GroupBox();
            this.rdoLoans = new System.Windows.Forms.RadioButton();
            this.rdoContacts = new System.Windows.Forms.RadioButton();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.lblReportDate = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvOverdue = new System.Windows.Forms.DataGridView();
            this.colLoanId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMemberEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoanDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaysLate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLateFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.grpColumns.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.pnlHeader.Controls.Add(this.grpColumns);
            this.pnlHeader.Controls.Add(this.lblHint);
            this.pnlHeader.Controls.Add(this.lblSummary);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1060, 126);
            this.pnlHeader.TabIndex = 0;
            //
            // grpColumns
            //
            this.grpColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpColumns.Controls.Add(this.rdoLoans);
            this.grpColumns.Controls.Add(this.rdoContacts);
            this.grpColumns.Location = new System.Drawing.Point(634, 19);
            this.grpColumns.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.grpColumns.Name = "grpColumns";
            this.grpColumns.Size = new System.Drawing.Size(400, 85);
            this.grpColumns.TabIndex = 3;
            this.grpColumns.TabStop = false;
            this.grpColumns.Text = "Include in table and CSV";
            //
            // rdoLoans
            //
            this.rdoLoans.AutoSize = true;
            this.rdoLoans.Checked = true;
            this.rdoLoans.Location = new System.Drawing.Point(16, 32);
            this.rdoLoans.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.rdoLoans.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoLoans.Name = "rdoLoans";
            this.rdoLoans.Size = new System.Drawing.Size(115, 19);
            this.rdoLoans.TabIndex = 0;
            this.rdoLoans.TabStop = true;
            this.rdoLoans.Text = "&Loan details only";
            this.rdoLoans.UseVisualStyleBackColor = true;
            //
            // rdoContacts
            //
            this.rdoContacts.AutoSize = true;
            this.rdoContacts.Location = new System.Drawing.Point(171, 32);
            this.rdoContacts.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.rdoContacts.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoContacts.Name = "rdoContacts";
            this.rdoContacts.Size = new System.Drawing.Size(160, 19);
            this.rdoContacts.TabIndex = 1;
            this.rdoContacts.Text = "Include member &contacts";
            this.rdoContacts.UseVisualStyleBackColor = true;
            this.rdoContacts.CheckedChanged += new System.EventHandler(this.rdoContacts_CheckedChanged);
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblHint.Location = new System.Drawing.Point(24, 80);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(570, 40);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = resources.GetString("lblHint.Text");
            //
            // lblSummary
            //
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblSummary.Location = new System.Drawing.Point(23, 51);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(505, 25);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "-";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblTitle.Location = new System.Drawing.Point(21, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(121, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Overdue loans";
            //
            // pnlActions
            //
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(23, 29, 36);
            this.pnlActions.Controls.Add(this.lblReportDate);
            this.pnlActions.Controls.Add(this.btnRefresh);
            this.pnlActions.Controls.Add(this.btnExport);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(0, 556);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1060, 64);
            this.pnlActions.TabIndex = 2;
            //
            // lblReportDate
            //
            this.lblReportDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReportDate.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblReportDate.Location = new System.Drawing.Point(755, 22);
            this.lblReportDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportDate.Name = "lblReportDate";
            this.lblReportDate.Size = new System.Drawing.Size(280, 18);
            this.lblReportDate.TabIndex = 2;
            this.lblReportDate.Text = "-";
            this.lblReportDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(232, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnExport
            //
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(22, 12);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 40);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export to CSV...";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // dgvOverdue
            //
            this.dgvOverdue.AllowUserToAddRows = false;
            this.dgvOverdue.AllowUserToDeleteRows = false;
            this.dgvOverdue.AllowUserToResizeRows = false;
            this.dgvOverdue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverdue.BackgroundColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.dgvOverdue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOverdue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoanId,
            this.colBookTitle,
            this.colMemberName,
            this.colMemberPhone,
            this.colMemberEmail,
            this.colLoanDate,
            this.colDueDate,
            this.colDaysLate,
            this.colLateFee});
            this.dgvOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOverdue.Location = new System.Drawing.Point(0, 126);
            this.dgvOverdue.MultiSelect = false;
            this.dgvOverdue.AccessibleName = "Overdue loans and estimated fees";
            this.dgvOverdue.Name = "dgvOverdue";
            this.dgvOverdue.ReadOnly = true;
            this.dgvOverdue.RowHeadersVisible = false;
            this.dgvOverdue.RowHeadersWidth = 82;
            this.dgvOverdue.RowTemplate.Height = 25;
            this.dgvOverdue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverdue.Size = new System.Drawing.Size(1060, 430);
            this.dgvOverdue.TabIndex = 1;
            //
            // colLoanId
            //
            this.colLoanId.DataPropertyName = "LoanId";
            this.colLoanId.FillWeight = 5F;
            this.colLoanId.HeaderText = "ID";
            this.colLoanId.MinimumWidth = 10;
            this.colLoanId.Name = "colLoanId";
            this.colLoanId.ReadOnly = true;
            //
            // colBookTitle
            //
            this.colBookTitle.DataPropertyName = "BookTitle";
            this.colBookTitle.FillWeight = 21F;
            this.colBookTitle.HeaderText = "Book";
            this.colBookTitle.MinimumWidth = 10;
            this.colBookTitle.Name = "colBookTitle";
            this.colBookTitle.ReadOnly = true;
            //
            // colMemberName
            //
            this.colMemberName.DataPropertyName = "MemberName";
            this.colMemberName.FillWeight = 15F;
            this.colMemberName.HeaderText = "Member";
            this.colMemberName.MinimumWidth = 10;
            this.colMemberName.Name = "colMemberName";
            this.colMemberName.ReadOnly = true;
            this.colMemberName.Visible = false;
            //
            // colMemberPhone
            //
            this.colMemberPhone.DataPropertyName = "MemberPhone";
            this.colMemberPhone.FillWeight = 11F;
            this.colMemberPhone.HeaderText = "Phone";
            this.colMemberPhone.MinimumWidth = 10;
            this.colMemberPhone.Name = "colMemberPhone";
            this.colMemberPhone.ReadOnly = true;
            this.colMemberPhone.Visible = false;
            //
            // colMemberEmail
            //
            this.colMemberEmail.DataPropertyName = "MemberEmail";
            this.colMemberEmail.FillWeight = 17F;
            this.colMemberEmail.HeaderText = "Email";
            this.colMemberEmail.MinimumWidth = 10;
            this.colMemberEmail.Name = "colMemberEmail";
            this.colMemberEmail.ReadOnly = true;
            this.colMemberEmail.Visible = false;
            //
            // colLoanDate
            //
            this.colLoanDate.DataPropertyName = "LoanDate";
            dataGridViewCellStyle1.Format = "yyyy-MM-dd";
            this.colLoanDate.DefaultCellStyle = dataGridViewCellStyle1;
            this.colLoanDate.FillWeight = 9F;
            this.colLoanDate.HeaderText = "Borrowed";
            this.colLoanDate.MinimumWidth = 10;
            this.colLoanDate.Name = "colLoanDate";
            this.colLoanDate.ReadOnly = true;
            //
            // colDueDate
            //
            this.colDueDate.DataPropertyName = "DueDate";
            dataGridViewCellStyle2.Format = "yyyy-MM-dd";
            this.colDueDate.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDueDate.FillWeight = 9F;
            this.colDueDate.HeaderText = "Due";
            this.colDueDate.MinimumWidth = 10;
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            //
            // colDaysLate
            //
            this.colDaysLate.DataPropertyName = "DaysLate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDaysLate.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDaysLate.FillWeight = 6F;
            this.colDaysLate.HeaderText = "Days late";
            this.colDaysLate.MinimumWidth = 10;
            this.colDaysLate.Name = "colDaysLate";
            this.colDaysLate.ReadOnly = true;
            //
            // colLateFee
            //
            this.colLateFee.DataPropertyName = "EstimatedLateFee";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            this.colLateFee.DefaultCellStyle = dataGridViewCellStyle4;
            this.colLateFee.FillWeight = 8F;
            this.colLateFee.HeaderText = "Fee (TL)";
            this.colLateFee.MinimumWidth = 10;
            this.colLateFee.Name = "colLateFee";
            this.colLateFee.ReadOnly = true;
            //
            // ReportsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.dgvOverdue);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 560);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reports - overdue loans";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpColumns.ResumeLayout(false);
            this.grpColumns.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.GroupBox grpColumns;
        private System.Windows.Forms.RadioButton rdoLoans;
        private System.Windows.Forms.RadioButton rdoContacts;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblReportDate;
        private System.Windows.Forms.DataGridView dgvOverdue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemberEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoanDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaysLate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLateFee;
    }
}
