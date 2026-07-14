using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagment.BLL.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        // GET: /Trainer/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(tracking: false, ct);
            return View(trainers);
        }

        // GET: /Trainer/Details/{id}
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["Error"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View( trainer);
        }

        // GET: /Trainer/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Trainer/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isEmailUnique = await _trainerService.IsEmailUniqueAsync(model.Email, null, ct);
            if (!isEmailUnique)
            {
                ModelState.AddModelError("Email", "Email already exists.");
            }

            var isPhoneUnique = await _trainerService.IsPhoneUniqueAsync(model.Phone, null, ct);
            if (!isPhoneUnique)
            {
                ModelState.AddModelError("Phone", "Phone number already exists.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result)
            {
                TempData["Success"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Trainer Creation Failed";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainer/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (model == null)
            {
                TempData["Error"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View( model);
        }

        // POST: /Trainer/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View( model);
            }

            var isEmailUnique = await _trainerService.IsEmailUniqueAsync(model.Email, id, ct);
            if (!isEmailUnique)
            {
                ModelState.AddModelError("Email", "Email already exists.");
            }

            var isPhoneUnique = await _trainerService.IsPhoneUniqueAsync(model.Phone, id, ct);
            if (!isPhoneUnique)
            {
                ModelState.AddModelError("Phone", "Phone number already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View( model);
            }

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (result > 0)
            {
                TempData["Success"] = "Trainer Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Trainer Update Failed";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainer/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["Error"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            var hasSessions = await _trainerService.HasActiveSessionsAsync(id, ct);
            if (hasSessions)
            {
                TempData["Error"] = "Cannot delete a trainer with scheduled sessions";
                return RedirectToAction(nameof(Index));
            }

            return View( trainer);
        }

        // POST: /Trainer/DeleteConfirmed/{id}
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var hasSessions = await _trainerService.HasActiveSessionsAsync(id, ct);
            if (hasSessions)
            {
                TempData["Error"] = "Cannot delete a trainer with scheduled sessions";
                return RedirectToAction(nameof(Index));
            }

            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (result > 0)
            {
                TempData["Success"] = "Trainer Deleted Successfully";
            }
            else if (result == -2)
            {
                TempData["Error"] = "Cannot delete a trainer with scheduled sessions";
            }
            else
            {
                TempData["Error"] = "Trainer Deletion Failed";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
