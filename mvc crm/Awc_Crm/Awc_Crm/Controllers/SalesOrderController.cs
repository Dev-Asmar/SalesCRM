using Microsoft.AspNetCore.Mvc;

namespace Awc_Crm.Controllers
{
    public class SalesOrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
