using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IBookService
    {
       List<Book> GetAllBook();
       bool UpdateBook(Book book);
        bool AddBook(Book book);
        bool DeleteBook(int id);
    }
}
