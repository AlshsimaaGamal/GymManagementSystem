using GymManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            var memberVM = _memberService.GetAllMember();
            return View(memberVM);
        }

        public IActionResult MemberDetails(int id)
        {
            var memberVM = _memberService.GetMemberDetails(id);
            return View(memberVM);
        }
        public IActionResult HealthRecordDetails(int id)
        {
            var memberVM = _memberService.GetMemberHealthRecord(id);
            return View(memberVM);
        }
    }
}
