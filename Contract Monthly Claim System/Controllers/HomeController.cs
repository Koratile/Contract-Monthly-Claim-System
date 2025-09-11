using System.Diagnostics;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // Simulate authentication (non-functional prototype)
            if (ModelState.IsValid)
            {
                // Redirect based on role
                return model.Role switch
                {
                    RoleType.Lecturer => RedirectToAction("Dashboard", "Lecturer"),
                    RoleType.Coordinator or RoleType.Manager => RedirectToAction("Dashboard", "Admin"),
                    _ => RedirectToAction("Index")
                };
            }
            return View(model);
        }
    }
}
