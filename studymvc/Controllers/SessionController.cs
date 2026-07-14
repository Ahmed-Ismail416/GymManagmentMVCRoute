using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagment.BLL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerService _trainerService;
        private readonly ICategoryService _categoryService;
        public SessionController(ISessionService sessionService, ITrainerService trainerService, ICategoryService categoryService)
        {
            _sessionService = sessionService;
            _trainerService = trainerService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            IEnumerable<TrainerSelectViewModel>? trainers = await _sessionService.GetTrainerForDropDownAsync();
            IEnumerable<CategorySelectViewModel>? Categories = await _sessionService.GetCategoriesForDropDownAsync();
            ViewBag.Categories = Categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.Id.ToString()
            }).ToList();
            ViewBag.Trainers = trainers.Select(s => new SelectListItem
            {
                Text = s.Name,
                Value = s.Id.ToString()
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            // Assuming you have a method to create a session in your service
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result.success)
            {
                TempData["Error"] = result.error;
                return View(model);
            }
            TempData["Success"] = "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (!session.success)
            {
                TempData["Error"] = session.error;
                return RedirectToAction(nameof(Index));
            }
            return View(session.data);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdate(id, ct);
            var trainers = await _sessionService.GetTrainerForDropDownAsync(ct);

            if (!session.success)
            {
                TempData["Error"] = session.error;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Trainers = trainers.Select(s => new SelectListItem
            {
                Text = s.Name,
                Value = s.Id.ToString()
            }).ToList();
            return View(session.data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _sessionService.GetTrainerForDropDownAsync(ct);
                ViewBag.Trainers = trainers.Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }).ToList();
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result.success)
            {
                ModelState.AddModelError(string.Empty, result.error);
                var trainers = await _sessionService.GetTrainerForDropDownAsync(ct);
                ViewBag.Trainers = trainers.Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }).ToList();
                return View(model);
            }

            TempData["Success"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var sessionResult = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (!sessionResult.success || sessionResult.data == null)
            {
                TempData["Error"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            var session = sessionResult.data;
            if (session.Status == "Ongoing")
            {
                TempData["Error"] = "Cannot delete an Ongoing session — members are training right now";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (!result.success)
            {
                TempData["Error"] = result.error;
                return RedirectToAction(nameof(Index));
            }


            TempData["Success"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
