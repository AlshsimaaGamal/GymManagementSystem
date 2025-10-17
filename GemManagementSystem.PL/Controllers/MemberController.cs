using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Members;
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

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateMember(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("ValidError", "One or more validation is field, Please try again");
                return View(nameof(Create), model);
            }

            bool addedResult = _memberService.CreateMember(model);
            if (addedResult)
                TempData["SuccessMessage"] = "Member Added Successfully";
            else
                TempData["ErrorMessage"] = "Field To Add Member ,Please Check email and phone";

            return RedirectToAction(nameof(Index));
        }

    }
}
