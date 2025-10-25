using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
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

        public IActionResult Edit(int id)
        {
            var memberToUpdate = _memberService.GetMemberToUpdate(id);
            if (memberToUpdate == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return View(nameof(Index));
            }
            return View(memberToUpdate);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("ValidError", "One or more validation is field, Please try again");
                return View(nameof(Edit), model);
            }
            bool isUpdated = _memberService.UpdateMember(id, model);
            if (isUpdated)
                TempData["SuccessMessage"] = "Member Updated Successfully";
            else
                TempData["ErrorMessage"] = "Field To Updated Member,Check Email Or Phone";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id can't be negative";
                return RedirectToAction(nameof(Index));
            }
            return View(id);
        }

        [HttpPost]
        public IActionResult ConfirmDelete(int id)
        {
            bool isdDeleted = _memberService.DeleteMember(id);
            if (!isdDeleted)
            {
                TempData["ErrorMessage"] = "Member not found or can't deleted";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
