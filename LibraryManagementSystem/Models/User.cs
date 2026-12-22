using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// A person who logs in to the program. Inherits Id and FullName
    /// from Person and adds the login data.
    /// </summary>
    public class User : Person
    {
        public const string ROLE_ADMIN = "Admin";
        public const string ROLE_LIBRARIAN = "Librarian";

        public string Username { get; private set; }

        public string Role { get; private set; }

        public DateTime CreatedAt { get; set; }

        public User()
        {
            Username = string.Empty;
            Role = ROLE_LIBRARIAN;
        }

        public User(int id, string fullName, string username, string role)
            : base(id, fullName)
        {
            Username = username;
            Role = role;
        }

        /// <summary>
        /// Used by the dashboard to decide which menus to show.
        /// </summary>
        public bool IsAdmin
        {
            get { return Role == ROLE_ADMIN; }
        }

        public override string GetDescription()
        {
            return FullName + " (" + Role + ")";
        }
    }
}
