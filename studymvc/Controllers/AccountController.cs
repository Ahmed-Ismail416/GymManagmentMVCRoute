using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagment.BLL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,ILogger<AccountController> logger, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _logger = logger;
            _signInManager = signInManager;
        }
        //login, logout, 
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            // Perform login logic here
            if(!ModelState.IsValid) return View(login);
            // For example, validate the email and password against a database
            var userExist = await _userManager.FindByEmailAsync(login.Email);
            // If login is successful, redirect to a different page
            if (userExist == null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid email or password.");
            }    
            var result = await _signInManager.PasswordSignInAsync(userExist, login.Password, login.RememberMe, false);
            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in Successfully.");
                return RedirectToAction("Index", "Home");
            }
            else if (result.IsLockedOut)
            {
                _logger.LogWarning("User account is locked out.");
                ModelState.AddModelError("InvalidLogin", "User account is locked out.");
                return View(login);
            }
            else
            {
                _logger.LogError("Invalid login attempt.");
                ModelState.AddModelError("InvalidLogin", "Invalid email or password.");
                return View(login);
            }
        }




        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Login", "Account");
        }


        [HttpGet]
        public  IActionResult AccessDenied()
        {
            return View();
        }
    }
}
