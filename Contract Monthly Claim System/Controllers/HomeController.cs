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

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.IsActive);

            // SIMPLE PASSWORD CHECK - compare plain text
            if (user != null && user.PasswordHash == model.Password)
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
