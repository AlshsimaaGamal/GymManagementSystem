using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPLanService _planService;

        public PlanController(IPLanService planService)
        {
            _planService = planService;
        }
        public IActionResult Index()
        {
            var models = _planService.GetAllPlans();
            return View(models);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id can't be negative";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planService.GetPlanDetails(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        public IActionResult TogglePlan(int id)
        {
            var result = _planService.TogglePlan(id);
            if (result == false)
            {
                TempData["ErrorMessage"] = "Can't Toggle this plan";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Plan Toggle Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "id can't be negative";
                return View(nameof(Index));
            }
            var model = _planService.GetPlanToUpdate(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return View(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdatePlanViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("ValidError", "One or more validation is invalid, please try again");
                return View(model);
            }
            bool isUpdated = _planService.UpdatePlan(id, model);
            if (!isUpdated)
            {
                TempData["ErrorMessage"] = "Field To Updated Plan";
                return View(model);
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
