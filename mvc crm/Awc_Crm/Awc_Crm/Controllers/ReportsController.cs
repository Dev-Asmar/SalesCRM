using Microsoft.AspNetCore.Mvc;

namespace Awc_Crm.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
