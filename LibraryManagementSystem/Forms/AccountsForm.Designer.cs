namespace LibraryManagementSystem.Forms
{
    partial class AccountsForm
    {
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.Label lblRole1;
        private System.Windows.Forms.Label lblRole2;
        private System.Windows.Forms.Label lblRole3;
        private System.Windows.Forms.Label lblRole4;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.saveAccounts = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtCurrent = new System.Windows.Forms.TextBox();
            this.lblRules = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtName1 = new System.Windows.Forms.TextBox();
            this.txtPassword1 = new System.Windows.Forms.TextBox();
            this.txtConfirm1 = new System.Windows.Forms.TextBox();
            this.txtName2 = new System.Windows.Forms.TextBox();
            this.txtPassword2 = new System.Windows.Forms.TextBox();
            this.txtConfirm2 = new System.Windows.Forms.TextBox();
            this.txtName3 = new System.Windows.Forms.TextBox();
            this.txtPassword3 = new System.Windows.Forms.TextBox();
            this.txtConfirm3 = new System.Windows.Forms.TextBox();
            this.txtName4 = new System.Windows.Forms.TextBox();
            this.txtPassword4 = new System.Windows.Forms.TextBox();
            this.txtConfirm4 = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.chkClassics = new System.Windows.Forms.CheckBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.lblRole1 = new System.Windows.Forms.Label();
            this.lblRole2 = new System.Windows.Forms.Label();
            this.lblRole3 = new System.Windows.Forms.Label();
            this.lblRole4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // saveAccounts
            //
            this.saveAccounts.DoWork += new System.ComponentModel.DoWorkEventHandler(this.saveAccounts_DoWork);
            this.saveAccounts.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.saveAccounts_RunWorkerCompleted);
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 17, 22);
            this.pnlHeader.Controls.Add(this.lblHeading);
            this.pnlHeader.Controls.Add(this.lblPurpose);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(780, 90);
            this.pnlHeader.TabIndex = 0;
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblHeading.Location = new System.Drawing.Point(72, 13);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(680, 34);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Set up your team";
            //
            // lblPurpose
            //
            this.lblPurpose.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblPurpose.Location = new System.Drawing.Point(74, 48);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(681, 39);
            this.lblPurpose.TabIndex = 2;
            this.lblPurpose.Text = "The first person manages the library. The other three can lend books and manage records.";
            //
            // lblCurrent
            //
            this.lblCurrent.Location = new System.Drawing.Point(24, 107);
            this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(730, 28);
            this.lblCurrent.TabIndex = 3;
            this.lblCurrent.Text = "Choose a username for each person. Use letters, dots, hyphens or underscores.";
            //
            // txtCurrent
            //
            this.txtCurrent.AccessibleName = "Current Admin password";
            this.txtCurrent.MaxLength = 128;
            this.txtCurrent.UseSystemPasswordChar = true;
            this.txtCurrent.Enabled = false;
            this.txtCurrent.Visible = false;
            this.txtCurrent.Location = new System.Drawing.Point(274, 105);
            this.txtCurrent.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrent.Name = "txtCurrent";
            this.txtCurrent.Size = new System.Drawing.Size(482, 26);
            this.txtCurrent.TabIndex = 4;
            //
            // lblRules
            //
            this.lblRules.ForeColor = System.Drawing.Color.FromArgb(187, 193, 201);
            this.lblRules.Location = new System.Drawing.Point(24, 341);
            this.lblRules.Name = "lblRules";
            this.lblRules.Size = new System.Drawing.Size(732, 26);
            this.lblRules.TabIndex = 26;
            this.lblRules.Text = "Use a different password for each person. Enter 10 digits for class or 12 to 128 characters.";
            //
            // btnSave
            //
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Location = new System.Drawing.Point(452, 402);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(166, 38);
            this.btnSave.TabIndex = 28;
            this.btnSave.Text = "Create library";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Location = new System.Drawing.Point(632, 402);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(124, 38);
            this.btnCancel.TabIndex = 29;
            this.btnCancel.Text = "Cancel";
            //
            // AccountsForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(23, 29, 36);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(780, 462);
            this.chkClassics.Name = "chkClassics";
            this.chkClassics.Location = new System.Drawing.Point(24, 365);
            this.chkClassics.Size = new System.Drawing.Size(730, 26);
            this.chkClassics.TabIndex = 27;
            this.chkClassics.Text = "Include 100 classics with covers alongside the 10 sample titles";
            this.lblRole.Location = new System.Drawing.Point(24, 147);
            this.lblRole.Size = new System.Drawing.Size(112, 23);
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblRole.Text = "Role";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.TabIndex = 5;
            this.lblRole.Name = "lblRole";
            this.lblName.Location = new System.Drawing.Point(148, 147);
            this.lblName.Size = new System.Drawing.Size(183, 23);
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblName.Text = "Username";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName.TabIndex = 6;
            this.lblName.Name = "lblName";
            this.lblPassword.Location = new System.Drawing.Point(350, 147);
            this.lblPassword.Size = new System.Drawing.Size(194, 23);
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblPassword.Text = "New password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Name = "lblPassword";
            this.lblConfirm.Location = new System.Drawing.Point(563, 147);
            this.lblConfirm.Size = new System.Drawing.Size(193, 23);
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(244, 177, 90);
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConfirm.TabIndex = 8;
            this.lblConfirm.Name = "lblConfirm";
            this.lblRole1.Location = new System.Drawing.Point(24, 177);
            this.lblRole1.Size = new System.Drawing.Size(115, 27);
            this.lblRole1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole1.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblRole1.Text = "Admin";
            this.lblRole1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole1.TabIndex = 9;
            this.lblRole1.Name = "lblRole1";
            this.lblRole2.Location = new System.Drawing.Point(24, 217);
            this.lblRole2.Size = new System.Drawing.Size(115, 27);
            this.lblRole2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole2.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblRole2.Text = "Librarian";
            this.lblRole2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole2.TabIndex = 13;
            this.lblRole2.Name = "lblRole2";
            this.lblRole3.Location = new System.Drawing.Point(24, 257);
            this.lblRole3.Size = new System.Drawing.Size(115, 27);
            this.lblRole3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole3.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblRole3.Text = "Librarian";
            this.lblRole3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole3.TabIndex = 17;
            this.lblRole3.Name = "lblRole3";
            this.lblRole4.Location = new System.Drawing.Point(24, 297);
            this.lblRole4.Size = new System.Drawing.Size(115, 27);
            this.lblRole4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole4.ForeColor = System.Drawing.Color.FromArgb(248, 240, 224);
            this.lblRole4.Text = "Librarian";
            this.lblRole4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole4.TabIndex = 21;
            this.lblRole4.Name = "lblRole4";
            this.Controls.Add(this.lblRole4);
            this.Controls.Add(this.lblRole3);
            this.Controls.Add(this.lblRole2);
            this.Controls.Add(this.lblRole1);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.chkClassics);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.txtCurrent);
            this.txtName1.Location = new System.Drawing.Point(148, 178);
            this.txtName1.Size = new System.Drawing.Size(183, 26);
            this.txtName1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName1.MaxLength = 32;
            this.txtName1.TabIndex = 10;
            this.txtName1.AccessibleName = "Admin 1 username";
            this.txtName1.Name = "txtName1";
            this.Controls.Add(this.txtName1);
            this.txtPassword1.Location = new System.Drawing.Point(350, 178);
            this.txtPassword1.Size = new System.Drawing.Size(194, 26);
            this.txtPassword1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword1.MaxLength = 128;
            this.txtPassword1.TabIndex = 11;
            this.txtPassword1.AccessibleName = "Admin 1 new password";
            this.txtPassword1.UseSystemPasswordChar = true;
            this.txtPassword1.Name = "txtPassword1";
            this.Controls.Add(this.txtPassword1);
            this.txtConfirm1.Location = new System.Drawing.Point(563, 178);
            this.txtConfirm1.Size = new System.Drawing.Size(193, 26);
            this.txtConfirm1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm1.MaxLength = 128;
            this.txtConfirm1.TabIndex = 12;
            this.txtConfirm1.AccessibleName = "Admin 1 confirm password";
            this.txtConfirm1.UseSystemPasswordChar = true;
            this.txtConfirm1.Name = "txtConfirm1";
            this.Controls.Add(this.txtConfirm1);
            this.txtName2.Location = new System.Drawing.Point(148, 218);
            this.txtName2.Size = new System.Drawing.Size(183, 26);
            this.txtName2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName2.MaxLength = 32;
            this.txtName2.TabIndex = 14;
            this.txtName2.AccessibleName = "Librarian 2 username";
            this.txtName2.Name = "txtName2";
            this.Controls.Add(this.txtName2);
            this.txtPassword2.Location = new System.Drawing.Point(350, 218);
            this.txtPassword2.Size = new System.Drawing.Size(194, 26);
            this.txtPassword2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword2.MaxLength = 128;
            this.txtPassword2.TabIndex = 15;
            this.txtPassword2.AccessibleName = "Librarian 2 new password";
            this.txtPassword2.UseSystemPasswordChar = true;
            this.txtPassword2.Name = "txtPassword2";
            this.Controls.Add(this.txtPassword2);
            this.txtConfirm2.Location = new System.Drawing.Point(563, 218);
            this.txtConfirm2.Size = new System.Drawing.Size(193, 26);
            this.txtConfirm2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm2.MaxLength = 128;
            this.txtConfirm2.TabIndex = 16;
            this.txtConfirm2.AccessibleName = "Librarian 2 confirm password";
            this.txtConfirm2.UseSystemPasswordChar = true;
            this.txtConfirm2.Name = "txtConfirm2";
            this.Controls.Add(this.txtConfirm2);
            this.txtName3.Location = new System.Drawing.Point(148, 258);
            this.txtName3.Size = new System.Drawing.Size(183, 26);
            this.txtName3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName3.MaxLength = 32;
            this.txtName3.TabIndex = 18;
            this.txtName3.AccessibleName = "Librarian 3 username";
            this.txtName3.Name = "txtName3";
            this.Controls.Add(this.txtName3);
            this.txtPassword3.Location = new System.Drawing.Point(350, 258);
            this.txtPassword3.Size = new System.Drawing.Size(194, 26);
            this.txtPassword3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword3.MaxLength = 128;
            this.txtPassword3.TabIndex = 19;
            this.txtPassword3.AccessibleName = "Librarian 3 new password";
            this.txtPassword3.UseSystemPasswordChar = true;
            this.txtPassword3.Name = "txtPassword3";
            this.Controls.Add(this.txtPassword3);
            this.txtConfirm3.Location = new System.Drawing.Point(563, 258);
            this.txtConfirm3.Size = new System.Drawing.Size(193, 26);
            this.txtConfirm3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm3.MaxLength = 128;
            this.txtConfirm3.TabIndex = 20;
            this.txtConfirm3.AccessibleName = "Librarian 3 confirm password";
            this.txtConfirm3.UseSystemPasswordChar = true;
            this.txtConfirm3.Name = "txtConfirm3";
            this.Controls.Add(this.txtConfirm3);
            this.txtName4.Location = new System.Drawing.Point(148, 298);
            this.txtName4.Size = new System.Drawing.Size(183, 26);
            this.txtName4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName4.MaxLength = 32;
            this.txtName4.TabIndex = 22;
            this.txtName4.AccessibleName = "Librarian 4 username";
            this.txtName4.Name = "txtName4";
            this.Controls.Add(this.txtName4);
            this.txtPassword4.Location = new System.Drawing.Point(350, 298);
            this.txtPassword4.Size = new System.Drawing.Size(194, 26);
            this.txtPassword4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword4.MaxLength = 128;
            this.txtPassword4.TabIndex = 23;
            this.txtPassword4.AccessibleName = "Librarian 4 new password";
            this.txtPassword4.UseSystemPasswordChar = true;
            this.txtPassword4.Name = "txtPassword4";
            this.Controls.Add(this.txtPassword4);
            this.txtConfirm4.Location = new System.Drawing.Point(563, 298);
            this.txtConfirm4.Size = new System.Drawing.Size(193, 26);
            this.txtConfirm4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm4.MaxLength = 128;
            this.txtConfirm4.TabIndex = 24;
            this.txtConfirm4.AccessibleName = "Librarian 4 confirm password";
            this.txtConfirm4.UseSystemPasswordChar = true;
            this.txtConfirm4.Name = "txtConfirm4";
            this.Controls.Add(this.txtConfirm4);
            this.Controls.Add(this.lblRules);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AccountsForm_FormClosing);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AccountsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Set up your team";
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker saveAccounts;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtCurrent;
        private System.Windows.Forms.TextBox txtName1;
        private System.Windows.Forms.TextBox txtPassword1;
        private System.Windows.Forms.TextBox txtConfirm1;
        private System.Windows.Forms.TextBox txtName2;
        private System.Windows.Forms.TextBox txtPassword2;
        private System.Windows.Forms.TextBox txtConfirm2;
        private System.Windows.Forms.TextBox txtName3;
        private System.Windows.Forms.TextBox txtPassword3;
        private System.Windows.Forms.TextBox txtConfirm3;
        private System.Windows.Forms.TextBox txtName4;
        private System.Windows.Forms.TextBox txtPassword4;
        private System.Windows.Forms.TextBox txtConfirm4;
        private System.Windows.Forms.Label lblRules;
        private System.Windows.Forms.CheckBox chkClassics;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
