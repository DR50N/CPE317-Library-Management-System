namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Base class for every person in the system. Member and User both
    /// inherit from it, so the data they share is written only once.
    /// It is abstract because a plain "person" is never stored on its own.
    /// </summary>
    public abstract class Person
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        protected Person()
        {
            FullName = string.Empty;
        }

        protected Person(int id, string fullName)
        {
            Id = id;
            FullName = fullName;
        }

        /// <summary>
        /// Every child class answers this in its own way. This is the
        /// polymorphism part of the project: the same call on a Member and
        /// on a User gives different text.
        /// </summary>
        public abstract string GetDescription();

        public override string ToString()
        {
            return FullName;
        }
    }
}
