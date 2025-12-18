using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Implementations;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/borrow")]
    public class BorrowingsController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowingsController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        [HttpGet]
        public ActionResult<List<Borrowing>> GetAllBooks()
        {
            var borrowing = _borrowService.GetAllBorrowing();
            return Ok(borrowing);
        }

        [HttpPut("{id}/borrow-date")]
        public IActionResult UpdateBorrowDate(int id, [FromBody] DateTime borrowDate)
        {
           
            var result = _borrowService.UpdateBorrowDate(id, borrowDate);

            return Ok(result);
        }

        [HttpPut("{id}/return-date")]
        public IActionResult UpdateReturnDate(int id, [FromBody] DateTime returnDate)
        {

            var result = _borrowService.UpdateBorrowDate(id, returnDate);

            return Ok(result);
        }

        [HttpPost]
        public ActionResult<string> Borrow(Borrowing borrowing)
        {
            var result = _borrowService.AddBorrowBook(borrowing);
            return Ok(result);
        }

    }
}
