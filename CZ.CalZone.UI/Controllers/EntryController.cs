using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CZ.CalZone.UI.Controllers
{
    public class EntryController : Controller
    {
        private readonly EntryManager entryManager;
        private readonly CustomerManager customerManager;
        private readonly FoodManager foodManager;

        private User? GetLoggedInUser()
        {
            return HttpContext?.Session.GetObject<User>("user");
        }

        public EntryController(DbContextOptions<CalZoneEntities> options, ILoggerFactory loggerFactory)
        {
            entryManager = new EntryManager(options, loggerFactory.CreateLogger<EntryManager>());
            customerManager = new CustomerManager(options, loggerFactory.CreateLogger<CustomerManager>());
            foodManager = new FoodManager(options, loggerFactory.CreateLogger<FoodManager>());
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
        
        private async Task LoadLookupsAsync(Guid? customerId = null, Guid? foodId = null, Guid? userId = null)
        {
            List<Customer> customers = await customerManager.LoadAsync();
            List<Food> foods = await foodManager.LoadAsync();

            // Only show customers belonging to the logged-in user.
            if (userId.HasValue)
            {
                customers = customers
                    .Where(c => c.UserId == userId.Value)
                    .ToList();
            }

            ViewBag.CustomerId = new SelectList(
                customers.Select(c => new { c.Id, Name = $"{c.FirstName} {c.LastName}" }),
                "Id",
                "Name",
                customerId);

            ViewBag.FoodId = new SelectList(
                foods.Select(f => new { f.Id, Name = $"{f.ProductBrand} - {f.Description}" }),
                "Id",
                "Name",
                foodId);

            ViewBag.Meals = new SelectList(new[] { "Breakfast", "Lunch", "Dinner", "Snack", "Other" });
            ViewBag.Customers = customers.ToDictionary(c => c.Id);
            ViewBag.Foods = foods.ToDictionary(f => f.Id);
        }

        [HttpGet]
        public async Task<IEnumerable<foods>> SearchFDC(string query)
        {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new();
            string adaptedQuery = query.Replace(" ", "%20");
            
            request.Method = HttpMethod.Get;
            request.RequestUri = new Uri($"https://api.nal.usda.gov/fdc/v1/foods/search?query={adaptedQuery}&dataType=Branded&pageSize=25&pageNumber=1&sortBy=dataType.keyword&sortOrder=asc&api_key=fTzqE5B2NkdTKTKJrJvO1L27nEc8uR17xMdEMPX4");

            HttpResponseMessage response = await client.SendAsync(request);
            var responseString = await response.Content.ReadAsStringAsync();

            var foodData = JsonConvert.DeserializeObject<FoodData>(responseString);
            var foods = foodData?.foods ?? new List<foods>();
            return foods;
        }

        [HttpPost]
        public async Task<Guid> AddFoodFromFDC(string fdcId)
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return Guid.Empty;
            }

            if (!Guid.TryParse(fdcId, out Guid guid))
            {
                //If the id is not a valid GUID, then we will call the FDC API to get the food data
                HttpClient client = new HttpClient();
                HttpRequestMessage request = new();
                int parsedFDCid = int.Parse(fdcId);
                request.Method = HttpMethod.Get;
                request.RequestUri = new Uri($"https://api.nal.usda.gov/fdc/v1/food/{parsedFDCid}?nutrients=203&nutrients=204&nutrients=205&nutrients=208&api_key=fTzqE5B2NkdTKTKJrJvO1L27nEc8uR17xMdEMPX4");

                HttpResponseMessage response = await client.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                var foods = JsonConvert.DeserializeObject<foods>(responseString);

                // 1. Establish the scaling factor (FDC baseline is 100g)
                // Fallback to 100 if servingSize is null so the math doesn't break
                double actualServingSize = foods.servingSize ?? 100.0;
                double scale = actualServingSize / 100.0;

                // 2. Extract the raw 100g amounts using a cleaner FirstOrDefault
                double rawCalories = foods.foodNutrients.FirstOrDefault(n => n.nutrient.Number == "208")?.amount ?? 0;
                double rawProtein = foods.foodNutrients.FirstOrDefault(n => n.nutrient.Number == "203")?.amount ?? 0;
                double rawCarbs = foods.foodNutrients.FirstOrDefault(n => n.nutrient.Number == "205")?.amount ?? 0;
                double rawFats = foods.foodNutrients.FirstOrDefault(n => n.nutrient.Number == "204")?.amount ?? 0;

                // 3. Create the new Food object, applying the scale and rounding to the nearest whole number
                Food newFood = new Food
                {
                    Id = Guid.NewGuid(),
                    Description = foods.description,
                    ServingSize = (int)actualServingSize,
                    Calories = (int)Math.Round(rawCalories * scale),
                    Protein = (int)Math.Round(rawProtein * scale),
                    Carbs = (int)Math.Round(rawCarbs * scale),
                    Fats = (int)Math.Round(rawFats * scale)
                };

                if (foods.brandName != null)
                    newFood.ProductBrand = foods.brandName;
                else if (foods.brandOwner != null)
                    newFood.ProductBrand = foods.brandOwner;
                else
                    newFood.ProductBrand = "Unknown";

                return await foodManager.InsertAsync(newFood);
            }

            return Guid.Empty;
        }

        public async Task<ActionResult> Index(DateTime? date)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            var selectedDate = (date ?? DateTime.Today).Date;
            ViewBag.SelectedDate = selectedDate;

            ViewBag.Title = "Food Entries";
            await LoadLookupsAsync(userId: user.Id);

            List<Customer> customers = await customerManager.LoadAsync();
            Customer? customer = customers.FirstOrDefault(c => c.UserId == user.Id);

            List<Entry> entries = new List<Entry>();

            if (customer != null)
            {
                // 1. Fetch BL progress
                var blProgress = await customerManager.GetDailyProgressAsync(customer.Id, selectedDate);

                // 2. Map to your exact UI ViewModel
                ViewBag.Progress = new CZ.CalZone.UI.ViewModels.CalorieProgress
                {
                    CurrentCalories = blProgress.CurrentCalories,
                    GoalCalories = blProgress.GoalCalories,
                    CurrentProtein = blProgress.CurrentProtein,
                    GoalProtein = blProgress.GoalProtein,
                    CurrentCarbs = blProgress.CurrentCarbs,
                    GoalCarbs = blProgress.GoalCarbs,
                    CurrentFats = blProgress.CurrentFats,
                    GoalFats = blProgress.GoalFats
                };

                // 3. Load entries
                entries = (await entryManager.LoadAsync())
                    .Where(e => e.CustomerId == customer.Id)
                    .ToList();
            }

            return View(entries);
        }

        public async Task<ActionResult> Details()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            ViewBag.Title = "Previous Days";
            await LoadLookupsAsync(userId: user.Id);

            Dictionary<Guid, Customer> customers = ViewBag.Customers as Dictionary<Guid, Customer>
                ?? new Dictionary<Guid, Customer>();

            List<Entry> entries = (await entryManager.LoadAsync())
                .Where(e => customers.ContainsKey(e.CustomerId) && e.Date.Date < DateTime.Today)
                .OrderByDescending(e => e.Date)
                .ToList();

            return View(entries);
        }

        public async Task<ActionResult> Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            List<Customer> customers = await customerManager.LoadAsync();

            Customer? customer = customers
                .FirstOrDefault(c => c.UserId == user.Id);

            ViewBag.Title = "Create an Entry";
            await LoadLookupsAsync(
                customer!.Id,
                userId: user.Id);
            return View(new Entry { Date = DateTime.Today, Quantity = 1, Meal = "Breakfast", CustomerId = customer.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Entry entry)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            List<Customer> customers = await customerManager.LoadAsync();

            Customer? customer = customers
                .FirstOrDefault(c => c.UserId == user.Id);

            if (customer == null)
                return NotFound("No customer profile found.");

            // Force the entry to belong to the logged-in user.
            entry.CustomerId = customer.Id;

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Create an Entry";

                await LoadLookupsAsync(
                    customer.Id,
                    entry.FoodId,
                    user.Id);

                return View(entry);
            }

            try
            {
                await entryManager.InsertAsync(entry);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Create an Entry";
                ViewBag.Error = ex.InnerException?.Message ?? ex.Message;

                await LoadLookupsAsync(
                    customer.Id,
                    entry.FoodId,
                    user.Id);

                return View(entry);
            }
        }

        public async Task<ActionResult> Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Edit an Entry";
            tblEntry row = await entryManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            Entry entry = entryManager.Map<tblEntry, Entry>(row);
            await LoadLookupsAsync(entry.CustomerId, entry.FoodId);
            return View(entry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Guid id, Entry entry)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                entry.Id = id;
                await entryManager.UpdateAsync(entry);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Edit an Entry";
                ViewBag.Error = ex.Message;
                await LoadLookupsAsync(entry.CustomerId, entry.FoodId);
                return View(entry);
            }
        }

        public async Task<ActionResult> Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Delete an Entry";
            tblEntry row = await entryManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            await LoadLookupsAsync(row.CustomerId, row.FoodId);
            return View(entryManager.Map<tblEntry, Entry>(row));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, Entry entry)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                await entryManager.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Delete an Entry";
                ViewBag.Error = ex.Message;
                await LoadLookupsAsync(entry.CustomerId, entry.FoodId);
                return View(entry);
            }
        }
    }
}
