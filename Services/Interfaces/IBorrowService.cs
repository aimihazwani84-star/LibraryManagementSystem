using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IBorrowService
    {
        List<Borrowing> GetAllBorrowing();
        bool UpdateBorrowDate(int id, DateTime borrowDate);
        bool AddBorrowBook(Borrowing borrowing);
    }
}
