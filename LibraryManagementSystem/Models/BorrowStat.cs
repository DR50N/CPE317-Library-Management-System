namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// One row of the "most borrowed books" statistic. The dashboard chart
    /// is filled from a list of these.
    /// </summary>
    public class BorrowStat
    {
        public int BookId { get; set; }

        public string Title { get; set; }

        public int TimesBorrowed { get; set; }

        public BorrowStat()
        {
            Title = string.Empty;
        }

        public BorrowStat(int bookId, string title, int timesBorrowed)
        {
            BookId = bookId;
            Title = title;
            TimesBorrowed = timesBorrowed;
        }
    }
}
