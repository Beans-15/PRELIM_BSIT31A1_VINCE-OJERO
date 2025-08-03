using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    // Controller to handle library operations like viewing, adding, borrowing, and returning books
    public class LibraryController : Controller
    {
        // Static list of books initialized with 10 sample books and their authors
        private static Library library = new Library
        {
            Id = 1,
            Location = "Main Campus",
            ListOfBooks = new List<Book>
            {
                new Book { Id = 1, Title = "Harry Potter", ISBN = "1111", AuthorId = 1, Author = new Author { Id = 1, Name = "J.K. Rowling", Biography = "British author" }},
                new Book { Id = 2, Title = "1984", ISBN = "2222", AuthorId = 2, Author = new Author { Id = 2, Name = "George Orwell", Biography = "English novelist" }},
                new Book { Id = 3, Title = "The Hobbit", ISBN = "3333", AuthorId = 3, Author = new Author { Id = 3, Name = "J.R.R. Tolkien", Biography = "Fantasy author" }},
                new Book { Id = 4, Title = "To Kill a Mockingbird", ISBN = "4444", AuthorId = 4, Author = new Author { Id = 4, Name = "Harper Lee", Biography = "American novelist" }},
                new Book { Id = 5, Title = "Pride and Prejudice", ISBN = "5555", AuthorId = 5, Author = new Author { Id = 5, Name = "Jane Austen", Biography = "Classic literature" }},
                new Book { Id = 6, Title = "The Da Vinci Code", ISBN = "6666", AuthorId = 6, Author = new Author { Id = 6, Name = "Dan Brown", Biography = "Thriller author" }},
                new Book { Id = 7, Title = "The Catcher in the Rye", ISBN = "7777", AuthorId = 7, Author = new Author { Id = 7, Name = "J.D. Salinger", Biography = "American author" }},
                new Book { Id = 8, Title = "The Great Gatsby", ISBN = "8888", AuthorId = 8, Author = new Author { Id = 8, Name = "F. Scott Fitzgerald", Biography = "1920s novelist" }},
                new Book { Id = 9, Title = "The Alchemist", ISBN = "9999", AuthorId = 9, Author = new Author { Id = 9, Name = "Paulo Coelho", Biography = "Brazilian author" }},
                new Book { Id = 10, Title = "Moby Dick", ISBN = "1010", AuthorId = 10, Author = new Author { Id = 10, Name = "Herman Melville", Biography = "American novelist" }}
            }
        };

        // Static list of authors (used to validate author IDs when adding books)
        private static List<Author> authors = new List<Author>
        {
            new Author { Id = 1, Name = "J.K. Rowling", Biography = "British author" },
            new Author { Id = 2, Name = "George Orwell", Biography = "English Novelist" },
            new Author { Id = 3, Name = "J.R.R. Tolkien", Biography = "Fantasy Author" },
            new Author { Id = 4, Name = "Harper Lee", Biography = "American Novelist" },
            new Author { Id = 5, Name = "Jane Austin", Biography = "Classic Literature" },
            new Author { Id = 2, Name = "Dan Brown", Biography = "Thriller Author" },
            new Author { Id = 2, Name = "J.D Salinger", Biography = "American Author" },
            new Author { Id = 2, Name = "F. Scott Fitzgerald", Biography = "1920s novelist" },
            new Author { Id = 2, Name = "Paulo Coelho", Biography = "Brazilian author" },
            new Author { Id = 2, Name = "Herman Melville", Biography = "American novelist" },
            new Author { Id = 2, Name = "George Orwell", Biography = "English novelist" }


        };

        // Static list of users (students or readers)
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Username = "student1", Email = "s1@email.com", BorrowedBooks = new List<Book>() }
        };

        // Display the Add Book form at the top and the list of books at the bottom
        public IActionResult Index()
        {
            // Prepare a ViewModel containing both the list of books and authors
            var model = new LibraryViewModel
            {
                Books = library.ListOfBooks,
                Authors = authors
            };
            return View(model);
        }

        // Handle adding a new book to the library
        [HttpPost]
        public IActionResult AddBook(string title, string isbn, int authorId)
        {
            // Look for the author based on the provided authorId
            var author = authors.FirstOrDefault(a => a.Id == authorId);
            if (author == null) return NotFound("Author not found.");

            // Create new book with auto-incremented Id and assign author
            var book = new Book
            {
                Id = library.ListOfBooks.Count + 1,
                Title = title,
                ISBN = isbn,
                Author = author,
                AuthorId = authorId
            };

            // Add the book to the library's book list
            library.ListOfBooks.Add(book);

            // Redirect back to the Index view to reflect the added book
            return RedirectToAction("Index");
        }

        // Handle borrowing a book by a user
        [HttpPost]
        public IActionResult BorrowBook(int userId, int bookId)
        {
            var user = users.FirstOrDefault(u => u.Id == userId);
            var book = library.ListOfBooks.FirstOrDefault(b => b.Id == bookId);

            // Check if book or user is not found, or if book is already borrowed
            if (user == null || book == null || book.IsBorrowed)
                return BadRequest("Invalid borrow attempt.");

            // Mark book as borrowed and add to user's borrowed list
            book.IsBorrowed = true;
            user.BorrowedBooks.Add(book);

            return RedirectToAction("Index");
        }

        // Handle returning a previously borrowed book
        [HttpPost]
        public IActionResult ReturnBook(int userId, int bookId)
        {
            var user = users.FirstOrDefault(u => u.Id == userId);
            var book = user?.BorrowedBooks.FirstOrDefault(b => b.Id == bookId);

            // Check if book exists in user's borrowed list
            if (book == null) return BadRequest("Book not found.");

            // Mark book as available and remove from user's list
            book.IsBorrowed = false;
            user.BorrowedBooks.Remove(book);

            return RedirectToAction("Index");
        }
    }

    // ViewModel used to pass both the list of books and authors to the view
    public class LibraryViewModel
    {
        public List<Book> Books { get; set; } // List of all books in the library
        public List<Author> Authors { get; set; } // List of available authors
    }
}
