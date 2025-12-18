using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/book")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public  ActionResult<List<Book>> GetAllBooks()
        {
            var books = _bookService.GetAllBook();
            return Ok(books);
        }

        [HttpPut]
        public ActionResult<string> UpdateBook(Book _book)
        {
            var result = _bookService.UpdateBook(_book);
            if (result)
            {
                return Ok("Successfully updated");
            }
            else
            {
                return ("Unsuccessfully updated");
            }
            
        }

        [HttpPost]
        public ActionResult<string> AddNewBook(Book book){
            var result = _bookService.AddBook(book);
            if (result)
            {
                return Ok("Successfully updated");
            }
            else
            {
                return ("Unsuccessfully updated");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<string> DeleteBook(int id)
        {
            var result = _bookService.DeleteBook(id);
            if (result)
            {
                return Ok("Successfully deleted");
            }
            else
            {
                return ("Unsuccessfully deleted");
            }
        }
    }
}
