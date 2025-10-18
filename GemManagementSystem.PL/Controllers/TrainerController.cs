using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public IActionResult Index()
        {
            var trainersVM = _trainerService.GetAll();
            return View(trainersVM);
        }
        public IActionResult TrainerDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "id can't be negative";
                return RedirectToAction(nameof(Index));
            }
            var trainerVM = _trainerService.GetTrainerDetails(id);
            if (trainerVM == null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerVM);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateTrainer(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("ValidError", "One or more validation is invalid, please try again");
                return View(model);
            }
            bool isAdded = _trainerService.CreateTrainer(model);
            if (!isAdded)
            {
                TempData["ErrorMessage"] = "felid to add trainer";
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));
        }

    }
}
