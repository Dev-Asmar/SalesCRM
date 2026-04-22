using Microsoft.AspNetCore.Mvc;

namespace Awc_Crm.Controllers
{
    public class CrmDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
