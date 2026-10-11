using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class FoodController : Controller
    {
        private readonly FoodManager foodManager;

        public FoodController(DbContextOptions<CalZoneEntities> options, ILogger<FoodManager> logger)
        {
            foodManager = new FoodManager(options, logger);
        }

        private ActionResult? EnsureAuthenticated()
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(UserController.Login), "User",
                    new { returnUrl = $"{Request.Path}{Request.QueryString}" });
            }

            return null;
        }

        public async Task<IEnumerable<Food>> GetFoods()
        {
            return await foodManager.LoadAsync();
        }

        public async Task<ActionResult> Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "List of Food Items";
            return View(await foodManager.LoadAsync());
        }

        public async Task<ActionResult> Details(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Details for a Food Item";
            tblFood row = await foodManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            return View(foodManager.Map<tblFood, Food>(row));
        }

        public ActionResult Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Create a Food Item";
            return View(new Food());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Food food)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                await foodManager.InsertAsync(food);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Create a Food Item";
                ViewBag.Error = ex.Message;
                return View(food);
            }
        }

        public async Task<ActionResult> Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Edit a Food Item";
            tblFood row = await foodManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            return View(foodManager.Map<tblFood, Food>(row));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Guid id, Food food)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                food.Id = id;
                await foodManager.UpdateAsync(food);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Edit a Food Item";
                ViewBag.Error = ex.Message;
                return View(food);
            }
        }

        public async Task<ActionResult> Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Delete a Food Item";
            tblFood row = await foodManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            return View(foodManager.Map<tblFood, Food>(row));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, Food food)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                await foodManager.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Delete a Food Item";
                ViewBag.Error = ex.Message;
                return View(food);
            }
        }
    }
}
