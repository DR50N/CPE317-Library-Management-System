using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// A person who borrows books. Inherits Id and FullName from Person
    /// and adds the contact details.
    /// </summary>
    public class Member : Person
    {
        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public DateTime JoinDate { get; set; }

        public string DisplayText
        {
            get { return "#" + Id + "  " + FullName; }
        }

        public Member()
        {
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            JoinDate = DateTime.Today;
        }

        public Member(int id, string fullName, string email, string phone)
            : base(id, fullName)
        {
            Email = email;
            Phone = phone;
            Address = string.Empty;
            JoinDate = DateTime.Today;
        }

        public override string GetDescription()
        {
            return FullName + " - " + Email;
        }
    }
}
