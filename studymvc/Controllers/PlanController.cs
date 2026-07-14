using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagment.Controllers
{
    [Authorize]
    public class planController : Controller
    {
       
        private readonly IPlanService _planService;
        public planController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct:ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planService.GetPlanDetailsAsync(id, CancellationToken.None);
            if (plan == null)
            {
                return NotFound();
            }
            return View(plan);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["Error"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, PlanEditViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (result == 0)
            {
                TempData["Error"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var result = await _planService.ActivatePlanAsync(id, ct);
            if (result == 0)
            {
                TempData["Error"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Plan Activated Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
