using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class HomeController : Controller
    {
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

        // POST login: stores Role and UserName in Session for demo purposes
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // validate credentials; here we store session values for demo
            HttpContext.Session.SetString("Role", model.Role.ToString()); // or use a static name like "Lecturer1"
            //HttpContext.Session.SetString("UserName", model.Email.Split('@')[0]);

            return RedirectToAction("Dashboard");
        }

        // Dashboard: role-aware (profile)
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role") ?? "Guest";
            ViewBag.Role = role;
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
