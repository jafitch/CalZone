using Microsoft.AspNetCore.Mvc;

namespace CZ.CalZone.UI.Controllers
{
    public class FoodController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "List of Food Items";
            return View();
        }


        // GET: FoodController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Details for a Food Item";
            //var entity = FoodManager.LoadById(id);
            return View(/*entity*/);
        }
    }
}
