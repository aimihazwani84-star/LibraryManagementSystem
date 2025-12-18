using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Book> GetAllBook()
        {
            return _context.Books.ToList();
        }
       
        public bool UpdateBook(Book book)
        {
            bool result = false;
            var existingBook = _context.Books.FindAsync(book.Id).Result;
            if(existingBook != null){
                existingBook.Title = book.Title;
                existingBook.ISBN = book.ISBN;
                existingBook.Author = book.Author;
                existingBook.IsAvailable = book.IsAvailable;
              
                _context.Books.Update(existingBook);
                _context.SaveChanges();
                result = true;
            }

            return result;
        }

        public bool AddBook(Book book)
        {
            bool result = false;
            try
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                result = true;
            }
            catch (Exception)
            {
                result = false;
            }
           
            return result;
        }

        public bool DeleteBook(int id)
        {
            bool result = false;
            try
            {
                var existingBook = _context.Books.FindAsync(id).Result;
                if (existingBook != null)
                {
                    _context.Books.Remove(existingBook);
                    _context.SaveChanges();
                    result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }

            return result;
        }
    }
}
