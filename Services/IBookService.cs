using BookManagementAPI.Models;

namespace BookManagementAPI.Services
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks();
        Book? GetBookById(int id);
        Book AddBook(Book book);
        bool UpdateBook(int id, Book book);
        bool DeleteBook(int id);
    }
}