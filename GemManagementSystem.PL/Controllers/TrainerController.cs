using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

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

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "id can't be negative";
                return View(nameof(Index));
            }
            var trainerToUpdate = _trainerService.GetTrainerToUpdate(id);
            if (trainerToUpdate == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return View(nameof(Index));
            }
            return View(trainerToUpdate);
        }
        [HttpPost]
        public IActionResult Edit(int id, UpdateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("ValidError", "One or more validation is field, Please try again");
                return View(nameof(Edit), model);
            }
            bool isUpdated = _trainerService.UpdateTrainer(id, model);
            if (isUpdated)
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
            else
                TempData["ErrorMessage"] = "Field To Updated Trainer,Check Email Or Phone";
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
            bool isdDeleted = _trainerService.DeleteTrainer(id);
            if (!isdDeleted)
            {
                TempData["ErrorMessage"] = "Trainer not found or can't deleted";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
