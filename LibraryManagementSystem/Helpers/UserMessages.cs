using System;
using System.Windows.Forms;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Helpers
{
    internal static class UserMessages
    {
        public static bool ConfirmDiscard(Form owner)
        {
            return MessageBox.Show(owner,
                "Discard your unsaved changes? Choose No to keep editing.",
                "Unsaved changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void DatabaseError(Exception error, string action)
        {
            if (error is LibraryRuleException)
            {
                MessageBox.Show(error.Message, "Library", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQLite and file exceptions can contain paths, query text or details of a record.
            MessageBox.Show(action + Environment.NewLine +
                "Close any other copy of the program, check access to the library folder and try again. " +
                "If this continues, keep the database and ask the administrator for help.",
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
