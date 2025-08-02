using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class User
    {
        public string Username { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}