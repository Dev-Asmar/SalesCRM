using Microsoft.AspNetCore.Mvc;

namespace Awc_Crm.Controllers
{
    public class QuotationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
