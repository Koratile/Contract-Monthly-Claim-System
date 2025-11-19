using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor injection
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Landing page
        public IActionResult Index()
        {
            return View();
        }

        // Show login view
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        // POST login: login with proper authentication
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.IsActive);

            if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("Role", user.Role.ToString());
                HttpContext.Session.SetString("UserEmail", user.Email);

                TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

                // Redirect based on role
                return user.Role switch
                {
                    RoleType.HR => RedirectToAction("Dashboard", "HR"),
                    RoleType.Lecturer => RedirectToAction("Dashboard", "Lecturer"),
                    RoleType.Coordinator => RedirectToAction("Dashboard", "Coordinator"),
                    RoleType.Manager => RedirectToAction("Dashboard", "Manager"),
                    _ => RedirectToAction("Dashboard", "Home")
                };
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        // Dashboard: role-aware (profile)
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role") ?? "Guest";
            var userName = HttpContext.Session.GetString("UserName") ?? "User";
            ViewBag.Role = role;
            ViewBag.UserName = userName;
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index");
        }
    }
}
