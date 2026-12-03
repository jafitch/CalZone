using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class RecipeController : GenericController<Recipe>
    {

        public RecipeController(ApiClient httpClient,
                                  ILogger<GenericController<Recipe>> logger)
                                  : base(httpClient, logger)
        { }

        /// <summary>
        /// Gets a dictionary of recipe category IDs and their display names
        /// </summary>
        private Dictionary<int, string> GetCategoryDictionary()
        {
            return new Dictionary<int, string>
            {
                { 1, "Breakfast" },
                { 2, "Lunch" },
                { 3, "Dinner" },
                { 4, "Appetizers/ Snacks" },
                { 5, "Side Dishes" },
                { 6, "Desserts" },
                { 7, "Drinks" },
                { 8, "Baking/Breads" },
                { 9, "Other" }
            };
        }

        public override IActionResult Index()
        {
            int? categoryFilter = Request.Query["categoryFilter"].ToString().Length > 0 ? int.Parse(Request.Query["categoryFilter"]) : null;

            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            try
            {
                ViewBag.Title = "List of Recipes";
                ViewBag.Categories = GetCategoryDictionary();
                ViewBag.SelectedCategory = categoryFilter;

                List<Recipe> recipes = apiClient.GetList<Recipe>("Recipe");

                // Apply category filter if provided
                if (categoryFilter.HasValue && categoryFilter.Value > 0)
                {
                    recipes = recipes.Where(r => r.Category == categoryFilter.Value).ToList();
                }

                return View(recipes);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Recipe>());
            }
        }

        public override IActionResult Details(Guid id)
        {
            

            ViewBag.Title = "Details for Recipe";
            return View();
        }

        public override IActionResult Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            Recipe? recipe = apiClient.GetItem<Recipe>("Recipe", id);
            if (recipe == null)
                return NotFound();

            if (recipe.UserId != user.Id)
                return RedirectToAction(nameof(Index));

            ViewBag.Title = "Edit a Recipe";
            return View(recipe); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Edit(Guid id, Recipe recipe, bool rollback = false)
        {
            
            User? user = CurrentUser();
            recipe.UserId = user!.Id;
            try
            {
                var response = apiClient.Put<Recipe>(recipe, "Recipe", id);
                var result = response.Content.ReadAsStringAsync().Result;
                return RedirectToAction("Index", "Recipe");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(recipe);
            }
        }

        public override IActionResult Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            Recipe? recipe = apiClient.GetItem<Recipe>("Recipe", id);
            if (recipe == null)
                return NotFound();

            if (recipe.UserId != user.Id)
                return RedirectToAction(nameof(Index));

            ViewBag.Title = "Delete Recipe";
            return View(recipe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Delete(Guid id, Recipe recipe, bool rollback = false)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            Recipe? existing = apiClient.GetItem<Recipe>("Recipe", id);
            if (existing == null)
                return NotFound();

            if (existing.UserId != user.Id)
                return RedirectToAction(nameof(Index));

            try
            {
                var response = apiClient.Delete("Recipe", id);
                if (!response.IsSuccessStatusCode)
                {
                    var error = response.Content.ReadAsStringAsync().Result;
                    ViewBag.Error = $"Delete failed ({(int)response.StatusCode}): {error}";
                    return View(existing);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(existing);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Create(Recipe recipe, bool rollback = false)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            recipe.UserId = user.Id;

            try
            {
                var response = apiClient.Post<Recipe>(recipe, "Recipe");
                var result = response.Content.ReadAsStringAsync().Result;

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API Error ({(int)response.StatusCode}): {result}";
                    return View(recipe);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(recipe);
            }
        }
    }
}
