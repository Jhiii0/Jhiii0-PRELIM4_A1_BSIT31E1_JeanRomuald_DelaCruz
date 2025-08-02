using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Users()
        {
            var users = new List<User>();

            var johnWick = new User
            {
                Username = "John Wick",
                BorrowedBooks = new List<Book>
                {
                    new Book { Title = "Testing", Author = "Aesop", Genre = "Kids", DateBorrowed = new DateTime(2025, 7, 29), DateReturned = null },
                    new Book { Title = "Art of War", Author = "Aesop", Genre = "Kids", DateBorrowed = new DateTime(2025, 7, 29), DateReturned = null },
                    new Book { Title = "Legend of Mana", Author = "Aesop", Genre = "Fiction", DateBorrowed = new DateTime(2025, 6, 18), DateReturned = null },
                    new Book { Title = "Grisomire", Author = "Aesop", Genre = "Horror", DateBorrowed = new DateTime(2025, 7, 27), DateReturned = null },
                    new Book { Title = "Recipe Book 1st edition", Author = "Aesop", Genre = "Horror", DateBorrowed = new DateTime(2025, 7, 29), DateReturned = new DateTime(2025, 7, 31) },
                    new Book { Title = "King Kong vs Me", Author = "Aesop", Genre = "Horror", DateBorrowed = new DateTime(2025, 8, 2), DateReturned = null }
                }
            };
            users.Add(johnWick);

            var johnDoe = new User
            {
                Username = "John Doe",
                BorrowedBooks = new List<Book>
                {
                    new Book { Title = "Legend of Aang", Author = "Aesop", Genre = "Kids", DateBorrowed = new DateTime(2025, 7, 29), DateReturned = null },
                    new Book { Title = "Art of War", Author = "Aesop", Genre = "Horror", DateBorrowed = new DateTime(2025, 8, 2), DateReturned = null },
                    new Book { Title = "Testing of Mana", Author = "Aesop", Genre = "Fiction", DateBorrowed = new DateTime(2025, 6, 19), DateReturned = null },
                    new Book { Title = "Grisomire XXX", Author = "Aesop", Genre = "Horror", DateBorrowed = new DateTime(2025, 7, 27), DateReturned = null }
                }
            };
            users.Add(johnDoe);

            return View(users);
        }
    }
}