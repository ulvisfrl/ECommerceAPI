using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers
{
    public class FaqController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
