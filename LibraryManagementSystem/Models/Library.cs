using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class Library
    {
        public int Id { get; set; } // Library ID
        public string Location { get; set; } // Location description
        public List<Book> ListOfBooks { get; set; } = new List<Book>(); // All books in the library
    }
}
