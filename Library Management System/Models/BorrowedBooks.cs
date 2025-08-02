using System;

namespace LibraryManagementSystem.Models
{
    public class BorrowedBook
    {
        public Book Book { get; set; }
        public DateTime DateBorrowed { get; set; }
        public DateTime? DateReturned { get; set; } // Nullable if not yet returned
    }
}
