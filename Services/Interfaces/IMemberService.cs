using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        List<Member> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        bool AddNewMember(Member member);
        bool UpdateMember(Member member);
        bool DeleteMember(int id);
    }
}
