using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class BorrowService : IBorrowService
    {
        private readonly LibraryDbContext _context;

        public BorrowService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Borrowing> GetAllBorrowing()
        {
            return _context.Borrowings
                            .Include(b => b.Book)
                            .Include(m => m.Member).ToList();
        }

        public bool UpdateBorrowDate(int id, DateTime borrowDate)
        {
            var borrowing = _context.Borrowings.Find(id);
            if (borrowing == null) return false;

            borrowing.BorrowDate = borrowDate;
            _context.SaveChanges();

            return true;
        }

        public bool UpdateReturnDate(int id, DateTime returnDate)
        {
            var borrowing = _context.Borrowings.Find(id);
            if (borrowing == null) return false;

            borrowing.ReturnDate = returnDate;
            _context.SaveChanges();

            return true;
        }

        public bool AddBorrowBook(Borrowing borrowing)
        {
            bool result = false;
            try
            {
                _context.Borrowings.Add(borrowing);
                _context.SaveChanges();
                result = true;
            }
            catch (Exception)
            {
                result = false;
            }

            return result;
        }
    }
}
