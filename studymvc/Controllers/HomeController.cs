using System.Diagnostics;
using GymManagement.PL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeStatsService _statsService;

        public HomeController(ILogger<HomeController> logger, IHomeStatsService statsService)
        {
            _logger = logger;
            _statsService = statsService;
        }
        [HttpGet("/index")] 
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var stats = await _statsService.GetHomeStatsAsync(ct);
            return View(stats);
        }
        [HttpGet("privacy/{id}/{name}/{disc}")]
        public IActionResult Privacy(int id,int name, int disc)
        {
            if(ModelState.IsValid)
            {
                // Process the valid data
            }
            else
            {
               return ValidationProblem(ModelState);
            }
            return View();
        }

     
    }
}
