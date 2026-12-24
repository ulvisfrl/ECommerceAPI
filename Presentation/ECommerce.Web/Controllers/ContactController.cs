using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
