using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class AccountsForm : Form
    {
        private readonly User currentUser;
        private bool replaceOriginal;
        private bool reset;
        private bool includeClassics;
        private string saveCaption;
        private readonly TextBox[] usernames;
        private readonly TextBox[] passwords;
        private readonly TextBox[] confirmations;

        public AccountsForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
            pnlHeader.Paint += LibraryArt.Header;
            LibraryStyle.Action(btnSave, true);
            usernames = new[] { txtName1, txtName2, txtName3, txtName4 };
            passwords = new[] { txtPassword1, txtPassword2, txtPassword3, txtPassword4 };
            confirmations = new[] { txtConfirm1, txtConfirm2, txtConfirm3, txtConfirm4 };
        }

        public AccountsForm(bool includeCollection) : this()
        {
            chkClassics.Checked = includeCollection;
            SuggestUsernames();
        }

        public static AccountsForm ForReplacement()
        {
            AccountsForm form = new AccountsForm();
            form.ConfigureExisting(false, true);
            return form;
        }

        public AccountsForm(User admin, bool resetSampleData) : this()
        {
            DbHelper.CheckAdminRole(admin);
            currentUser = admin;
            ConfigureExisting(resetSampleData, !resetSampleData && DbHelper.HasOriginalAccounts());
        }

        // Only optional username suggestions live beside this particular copy. Never passwords.
        private void SuggestUsernames()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "team.aliases");
            try
            {
                if (!File.Exists(path)) return;
                string[] names = File.ReadAllLines(path);
                if (names.Length != 4) throw new InvalidDataException();
                for (int i = 0; i < names.Length; i++) usernames[i].Text = names[i].Trim();
            }
            catch (Exception)
            {
                MessageBox.Show("The suggested usernames could not be loaded. Please type them here.",
                    "Team setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigureExisting(bool resetRecords, bool replacing)
        {
            reset = resetRecords;
            replaceOriginal = replacing;
            chkClassics.Visible = false;
            txtCurrent.Enabled = txtCurrent.Visible = true;
            lblCurrent.Width = txtCurrent.Left - lblCurrent.Left;
            lblCurrent.Text = "Current administrator password";
            AcceptButton = null;
            if (reset)
            {
                Text = lblHeading.Text = "Reset sample data";
                lblPurpose.Text = "This permanently replaces books, members and loans. Team accounts stay unchanged.";
                foreach (Control field in Controls)
                    if (field.Top >= lblRole.Top && field != btnSave && field != btnCancel) field.Visible = false;
                btnSave.Text = "Reset library";
                if (!SystemInformation.HighContrast)
                {
                    btnSave.BackColor = LibraryStyle.Red;
                    btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSalmon;
                }
                btnSave.Top = btnCancel.Top = txtCurrent.Bottom + 25;
                ClientSize = new System.Drawing.Size(ClientSize.Width, btnCancel.Bottom + 22);
            }
            else if (replaceOriginal)
            {
                Text = lblHeading.Text = "Set up your team";
                lblPurpose.Text = "Saving replaces both original sign-ins. Your books, members and loans stay in place.";
                btnSave.Text = "Replace accounts";
                SuggestUsernames();
            }
            else
            {
                Text = lblHeading.Text = "Account passwords";
                lblPurpose.Text = "Enter and confirm a new password only for the people who need a change.";
                btnSave.Text = "Save passwords";
                lblRules.Text = "Use 10 digits or 12 to 128 characters. Leave both fields blank to keep a password unchanged.";
                string[] names = DbHelper.GetTeamNames(currentUser);
                for (int i = 0; i < names.Length; i++)
                {
                    usernames[i].Text = names[i];
                    usernames[i].ReadOnly = true;
                    usernames[i].TabStop = false;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (saveAccounts.IsBusy) return;
            if ((currentUser != null || replaceOriginal) && txtCurrent.TextLength == 0)
            {
                Warn("Enter the current administrator password.", txtCurrent);
                return;
            }
            string[] names = new string[4];
            string[] values = new string[4];
            if (!reset)
            {
                for (int i = 0; i < names.Length; i++)
                {
                    names[i] = usernames[i].Text.Trim();
                    values[i] = passwords[i].Text;
                    if (values[i] != confirmations[i].Text)
                    {
                        Warn("The passwords on row " + (i + 1) + " do not match.", confirmations[i]);
                        return;
                    }
                }
                try
                {
                    PasswordHasher.ValidateTeam(names, values, currentUser != null && !replaceOriginal);
                }
                catch (LibraryRuleException ex)
                {
                    Warn(ex.Message, passwords[0]);
                    return;
                }
            }
            includeClassics = chkClassics.Checked;
            string current = txtCurrent.Text;
            txtCurrent.Clear();
            saveCaption = btnSave.Text;
            btnSave.Text = "Saving...";
            Enabled = false;
            UseWaitCursor = true;
            saveAccounts.RunWorkerAsync(new object[] { current, names, values });
        }

        // The worker uses only captured values. Controls stay on the UI thread.
        private void saveAccounts_DoWork(object sender, DoWorkEventArgs e)
        {
            object[] input = (object[])e.Argument;
            string current = (string)input[0];
            string[] names = (string[])input[1];
            string[] values = (string[])input[2];
            if (replaceOriginal)
                DbHelper.ReplaceOriginalAccounts(current, names, values);
            else if (currentUser == null)
                DbInitializer.CreateSampleData(names, values, includeClassics);
            else if (reset)
                DbInitializer.ResetSampleData(currentUser, current);
            else
                DbHelper.ChangeAccountPasswords(currentUser, current, names, values);
        }

        private void saveAccounts_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            UseWaitCursor = false;
            Enabled = true;
            btnSave.Text = saveCaption;
            if (e.Error != null)
            {
                UserMessages.DatabaseError(e.Error, "The accounts could not be saved.");
                txtCurrent.Focus();
                return;
            }
            foreach (TextBox field in passwords) field.Clear();
            foreach (TextBox field in confirmations) field.Clear();
            DialogResult = DialogResult.OK;
        }

        private void AccountsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = saveAccounts.IsBusy;
        }

        private void Warn(string message, TextBox field)
        {
            MessageBox.Show(this, message, "Account passwords", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
            field.SelectAll();
        }
    }
}
