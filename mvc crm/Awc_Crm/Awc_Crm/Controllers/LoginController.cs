using Microsoft.AspNetCore.Mvc;
using Awc_Crm.Models;

namespace Awc_Crm.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            // If user is already logged in, redirect to dashboard
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "CrmDashboard");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // TODO: Replace with actual authentication logic (database check)
                if (model.Username == "admin" && model.Password == "password123")
                {
                    // Store user information in session
                    HttpContext.Session.SetString("UserId", "1");
                    HttpContext.Session.SetString("Username", model.Username);
                    HttpContext.Session.SetString("UserRole", "Admin");

                    return Json(new { success = true, message = "Login successful!" });
                }
                else
                {
                    return Json(new { success = false, message = "Invalid username or password!" });
                }
            }

            return Json(new { success = false, message = "Please fill all fields correctly!" });
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}