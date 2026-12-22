using System;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Forms;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (!DbInitializer.EnsureCreated())
                {
                    bool rehearsal = Array.IndexOf(Environment.GetCommandLineArgs(), "--course-demo") >= 0;
                    using (AccountsForm setup = new AccountsForm(!rehearsal))
                    {
                        if (setup.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }
                    }
                }
                else if (DbHelper.HasOriginalAccounts())
                {
                    // Cancel keeps the existing library usable until the team is ready.
                    using (AccountsForm team = AccountsForm.ForReplacement())
                    {
                        team.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                UserMessages.DatabaseError(ex, "The library could not be opened.");
                return;
            }

            // Login, then dashboard. When the dashboard is closed by the
            // Logout menu we come back round and ask for a login again;
            // Exit or the X button ends the loop and the program.
            bool askForLoginAgain = true;
            while (askForLoginAgain)
            {
                User loggedInUser = ShowLogin();
                if (loggedInUser == null)
                {
                    // Cancel or the X button on the login window.
                    return;
                }

                askForLoginAgain = ShowDashboard(loggedInUser);
            }
        }

        /// <summary>
        /// Runs the dashboard and returns true when it was closed by Logout,
        /// which means the login screen should come back.
        /// </summary>
        private static bool ShowDashboard(User loggedInUser)
        {
            using (MainForm mainForm = new MainForm(loggedInUser))
            {
                Application.Run(mainForm);
                return mainForm.LogoutRequested;
            }
        }

        /// <summary>
        /// Shows the login window and returns the user who logged in, or
        /// null when the window was cancelled.
        /// </summary>
        private static User ShowLogin()
        {
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    return null;
                }
                return loginForm.LoggedInUser;
            }
        }
    }
}
