using System;
using System.ComponentModel;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// Asks for a username and password and checks them against the Users
    /// table. When it succeeds, Program reads LoggedInUser and passes it on
    /// to the dashboard.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>
        /// The user who just logged in. Null until the login succeeds.
        /// </summary>
        public User LoggedInUser { get; private set; }
        private int failedAttempts;

        public LoginForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
            pnlHeader.Paint += LibraryArt.Bookcases;
            LibraryStyle.Action(btnLogin, true);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (timerRetry.Enabled || checkLogin.IsBusy)
            {
                return;
            }
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0)
            {
                MessageBox.Show("Please type your username.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password.Length == 0)
            {
                MessageBox.Show("Please type your password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            txtPassword.Clear();
            btnLogin.Text = "Checking...";
            Enabled = false;
            UseWaitCursor = true;
            checkLogin.RunWorkerAsync(new string[] { username, password });
        }

        private void checkLogin_DoWork(object sender, DoWorkEventArgs e)
        {
            string[] credentials = (string[])e.Argument;
            e.Result = DbHelper.Login(credentials[0], credentials[1]);
        }

        private void checkLogin_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Enabled = true;
            UseWaitCursor = false;
            btnLogin.Text = "Login";
            if (e.Error != null)
            {
                UserMessages.DatabaseError(e.Error, "The login could not be checked.");
                return;
            }

            LoggedInUser = e.Result as User;
            if (LoggedInUser == null)
            {
                failedAttempts++;
                if (failedAttempts >= 3)
                {
                    LibraryStyle.Action(btnLogin, false);
                    btnLogin.Text = "Wait 5 seconds";
                    timerRetry.Start();
                }
                MessageBox.Show(this, "Wrong username or password.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = checkLogin.IsBusy;
        }

        private void timerRetry_Tick(object sender, EventArgs e)
        {
            timerRetry.Stop();
            btnLogin.Text = "Login";
            LibraryStyle.Action(btnLogin, true);
        }
    }
}
