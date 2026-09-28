using Microsoft.AspNetCore.Mvc;

namespace CZ.CalZone.UI.Controllers
{
    public class FoodController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
