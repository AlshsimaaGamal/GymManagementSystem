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
    }
}
