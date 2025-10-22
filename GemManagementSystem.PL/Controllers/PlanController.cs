using GymManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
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
    }
}
