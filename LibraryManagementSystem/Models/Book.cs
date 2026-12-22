using System.ComponentModel;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// One title in the catalogue. TotalCopies is how many the library owns,
    /// AvailableCopies is how many are on the shelf right now.
    /// </summary>
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string Category { get; set; }

        public int Year { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }

        /// <summary>
        /// Path relative to the exe, for example "Images\cover1.jpg".
        /// Empty when the book has no cover picture.
        /// </summary>
        public string CoverImagePath { get; set; }

        public Book()
        {
            Title = string.Empty;
            Author = string.Empty;
            Category = string.Empty;
            CoverImagePath = string.Empty;
        }

        public Book(string title, string author, string category, int year, int totalCopies)
        {
            Title = title;
            Author = author;
            Category = category;
            Year = year;
            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
            CoverImagePath = string.Empty;
        }

        // Only the availability flag can be hidden from data binding.
        [Browsable(false)]
        public bool IsAvailable
        {
            get { return AvailableCopies > 0; }
        }

        /// <summary>
        /// Text shown in the book ComboBox on the borrow screen.
        /// </summary>
        public string DisplayText
        {
            get { return "#" + BookId + "  " + Title + " - " + Author + "  (" + AvailableCopies + " available)"; }
        }

        public override string ToString()
        {
            return Title;
        }
    }
}
