using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly LibraryDbContext _context;

        public MemberService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Member> GetAllAsync()
        {
            return  _context.Members.ToList();
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }
        public bool AddNewMember(Member member)
        {
            bool result = false;
            try
            {
                _context.Members.Add(member);
                _context.SaveChanges();
                result = true;
            }
            catch (Exception)
            {
                result = false;
            }

            return result;
        }

        public bool UpdateMember(Member member)
        {
            bool result = false;
            var existingMember = _context.Members.FindAsync(member.Id).Result;
            if (existingMember != null)
            {
                existingMember.Name = member.Name;
                existingMember.Email = member.Email;

                _context.Members.Update(existingMember);
                _context.SaveChanges();
                result = true;
            }

            return result;
        }
        public bool DeleteMember(int id)
        {
            bool result = false;
            try
            {
                var existingMember = _context.Members.FindAsync(id).Result;
                if (existingMember != null)
                {
                    _context.Members.Remove(existingMember);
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
