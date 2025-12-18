using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Implementations;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public ActionResult<List<Member>> GetAllMember()
        {
            var members = _memberService.GetAllAsync();
            return Ok(members);
        }

        [HttpPost]
        public ActionResult<string> AddNewMember(Member member)
        {
            var result = _memberService.AddNewMember(member);
            if (result)
            {
                return Ok("Successfully updated");
            }
            else
            {
                return ("Unsuccessfully updated");
            }
        }

        [HttpPut]
        public ActionResult<string> UpdateMember(Member member)
        {
            var result = _memberService.UpdateMember(member);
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
            var result = _memberService.DeleteMember(id);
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
