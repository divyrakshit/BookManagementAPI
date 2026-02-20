using BookManagementAPI.Models;

namespace BookManagementAPI.Services
{
    public class BookService : IBookService
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565" },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061120084" },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", ISBN = "9780451526342" }
        };

        private static int _nextId = 4;

        public IEnumerable<Book> GetAllBooks()
        {
            return _books.ToList();
        }

        public Book? GetBookById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        public Book AddBook(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
            return book;
        }

        public bool UpdateBook(int id, Book book)
        {
            var existingBook = GetBookById(id);
            if (existingBook == null)
                return false;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            return true;
        }

        public bool DeleteBook(int id)
        {
            var book = GetBookById(id);
            if (book == null)
                return false;

            _books.Remove(book);
            return true;
        }
    }
}