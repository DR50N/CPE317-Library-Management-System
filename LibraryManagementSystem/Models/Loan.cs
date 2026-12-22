using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// One borrowing record: which book went to which member, when it is
    /// due back, and whether it has come back yet.
    /// </summary>
    public class Loan
    {
        /// <summary>Fee charged for every day past the due date.</summary>
        public const double LATE_FEE_PER_DAY = 2.0;

        /// <summary>How long a book is lent for by default.</summary>
        public const int DEFAULT_LOAN_DAYS = 14;

        public int LoanId { get; set; }

        public int BookId { get; set; }

        public int MemberId { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime DueDate { get; set; }

        /// <summary>Null while the book is still out.</summary>
        public DateTime? ReturnDate { get; set; }

        public double LateFee { get; set; }

        // Filled in by the JOIN in DbHelper, so the grids can show real
        // names instead of raw id numbers.
        public string BookTitle { get; set; }
        public string CoverImagePath { get; set; }

        public string MemberName { get; set; }

        // Names and titles can repeat. The desk uses the same IDs as the pickers.
        public string BookDisplay
        {
            get { return "#" + BookId + "  " + BookTitle; }
        }

        public string MemberDisplay
        {
            get { return "#" + MemberId + "  " + MemberName; }
        }

        // The overdue report has to say who to call, so the contact details
        // travel with the loan instead of being looked up row by row.
        public string MemberPhone { get; set; }

        public string MemberEmail { get; set; }

        public Loan()
        {
            BookTitle = string.Empty;
            MemberName = string.Empty;
            MemberPhone = string.Empty;
            MemberEmail = string.Empty;
            LoanDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(DEFAULT_LOAN_DAYS);
        }

        public Loan(int bookId, int memberId, DateTime dueDate)
            : this()
        {
            BookId = bookId;
            MemberId = memberId;
            DueDate = dueDate;
        }

        public bool IsReturned
        {
            get { return ReturnDate.HasValue; }
        }

        /// <summary>
        /// Days past the due date. For a returned book it is measured up to
        /// the return day, for a book still out it is measured up to today.
        /// Zero when the loan is not late.
        /// </summary>
        public int DaysLate
        {
            get
            {
                DateTime endDate = ReturnDate.HasValue ? ReturnDate.Value : DateTime.Today;
                return CountLateDays(DueDate, endDate);
            }
        }

        public bool IsOverdue
        {
            get { return !IsReturned && DaysLate > 0; }
        }

        /// <summary>
        /// What the member would pay if the book was handed in today. Used
        /// by the overdue report; the real fee is written on return.
        /// </summary>
        public double EstimatedLateFee
        {
            get { return DaysLate * LATE_FEE_PER_DAY; }
        }

        // A later change to the daily rate must not rewrite historical charges.
        public double DisplayFee
        {
            get { return IsReturned ? LateFee : EstimatedLateFee; }
        }

        /// <summary>Readable state for the loans grid.</summary>
        public string Status
        {
            get
            {
                if (IsReturned)
                {
                    return "Returned";
                }
                if (IsOverdue)
                {
                    return DaysLate == 1 ? "1 day late" : DaysLate + " days late";
                }
                return DueDate.Date == DateTime.Today ? "Due today" : "Borrowed";
            }
        }

        /// <summary>
        /// The late fee rule in one place: 2 TL for every day past the due
        /// date, and nothing at all when the book comes back on time.
        /// </summary>
        public static double CalculateLateFee(DateTime dueDate, DateTime returnDate)
        {
            return CountLateDays(dueDate, returnDate) * LATE_FEE_PER_DAY;
        }

        private static int CountLateDays(DateTime dueDate, DateTime endDate)
        {
            return Math.Max(0, (endDate.Date - dueDate.Date).Days);
        }
    }
}
