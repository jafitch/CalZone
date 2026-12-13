using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using FVTC.Utility;
using CZ.CalZone.UI.Models;
using CZ.CalZone.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CZ.CalZone.UI.Controllers
{
    public class EntryController : GenericController<Entry>
    {

        public EntryController(
            ApiClient httpClient,
            ILogger<GenericController<Entry>> logger)
            : base(httpClient, logger)
        {
        }
        
        private void LoadLookups(Guid? customerId = null, Guid? foodId = null, Guid? userId = null)
        {
            List<Customer> customers = apiClient.GetList<Customer>("Customer");
            List<Food> foods = apiClient.GetList<Food>("Food");

            if (userId.HasValue)
            {
                customers = customers
                    .Where(c => c.UserId == userId.Value)
                    .ToList();
            }

            ViewBag.CustomerOptions = new SelectList(
                customers.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.FirstName} {c.LastName}"
                }),
                "Value",
                "Text",
                customerId?.ToString());

            ViewBag.FoodOptions = new SelectList(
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
                    Calories = Math.Round(rawCalories * scale),
                    Protein = Math.Round(rawProtein * scale),
                    Carbs = Math.Round(rawCarbs * scale),
                    Fats = Math.Round(rawFats * scale)
                };

                if (foods.brandName != null)
                    newFood.ProductBrand = foods.brandName;
                else if (foods.brandOwner != null)
                    newFood.ProductBrand = foods.brandOwner;
                else
                    newFood.ProductBrand = "Unknown";

                try
                {
                    // Save Food through CalZone API
                    HttpResponseMessage apiResponse =
                        apiClient.Post<Food>(newFood, "Food");

                    if (!apiResponse.IsSuccessStatusCode)
                        return Guid.Empty;

                    return newFood.Id;
                }
                catch
                {
                    return Guid.Empty;
                }
            }
            return guid;
        }

        [Route("Entry/{action}/{date?}")]
        public override IActionResult Index()
        {
            try
            {
                ActionResult? auth = EnsureAuthenticated();
                if (auth != null) return auth;

                User? user = CurrentUser();
                if (user == null)
                    return RedirectToAction("Login", "User");

                // Extract date from route data
                var dateParam = RouteData.Values["date"]?.ToString();
                var selectedDate = (DateTime.TryParse(dateParam, out var parsedDate) 
                    ? parsedDate 
                    : DateTime.Today).Date;
                
                ViewBag.SelectedDate = selectedDate;
                ViewBag.Title = "Food Entries";
                ViewBag.PreviousDays = new List<PreviousDayPoint>();
                
                LoadLookups(userId: user.Id);

                var customers = apiClient.GetList<Customer>("Customer");
                var customer = customers.FirstOrDefault(c => c.UserId == user.Id);

                var entries = new List<Entry>();

                if (customer != null)
                {
                    entries = apiClient.GetList<Entry>("Entry")
                        .Where(e => e.CustomerId == customer.Id)
                        .ToList();

                    var foods = ViewBag.Foods as Dictionary<Guid, Food> ?? new Dictionary<Guid, Food>();
                    var filteredEntries = entries.Where(e => e.Date.Date == selectedDate).ToList();

                    ViewBag.Progress = new CZ.CalZone.UI.ViewModels.CalorieProgress
                    {
                        GoalCalories = customer.DailyCaloricIntake,
                        CurrentCalories = filteredEntries.Sum(e => (foods.GetValueOrDefault(e.FoodId)?.Calories ?? 0) * e.Quantity),
                        GoalProtein = (customer.DailyCaloricIntake * 0.30) / 4.0,
                        CurrentProtein = filteredEntries.Sum(e => (foods.GetValueOrDefault(e.FoodId)?.Protein ?? 0) * e.Quantity),
                        GoalCarbs = (customer.DailyCaloricIntake * 0.40) / 4.0,
                        CurrentCarbs = filteredEntries.Sum(e => (foods.GetValueOrDefault(e.FoodId)?.Carbs ?? 0) * e.Quantity),
                        GoalFats = (customer.DailyCaloricIntake * 0.30) / 9.0,
                        CurrentFats = filteredEntries.Sum(e => (foods.GetValueOrDefault(e.FoodId)?.Fats ?? 0) * e.Quantity)
                    };

                    double Nutrient(IEnumerable<Entry> dayEntries, Func<Food, double> pick) =>
                        dayEntries.Sum(e => (foods.GetValueOrDefault(e.FoodId) is Food food ? pick(food) : 0) * e.Quantity);

                    var windowStart = DateTime.Today.AddDays(-30);
                    ViewBag.PreviousDays = Enumerable.Range(0, 30)
                        .Select(offset =>
                        {
                            var day = windowStart.AddDays(offset);
                            var dayEntries = entries.Where(e => e.Date.Date == day).ToList();
                            return new PreviousDayPoint
                            {
                                Date = day,
                                Calories = Nutrient(dayEntries, food => food.Calories),
                                Protein = Nutrient(dayEntries, food => food.Protein),
                                Carbs = Nutrient(dayEntries, food => food.Carbs),
                                Fats = Nutrient(dayEntries, food => food.Fats)
                            };
                        })
                        .ToList();
                }

                return View(entries);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Entry>());
            }
        }

        [NonAction]
        public override IActionResult Details(Guid id)
        {
            return base.Details(id);
        }

        public ActionResult Details()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            ViewBag.Title = "Previous Days";

            List<Customer> customers =
                apiClient.GetList<Customer>("Customer");

            Customer? customer = customers
                .FirstOrDefault(c => c.UserId == user.Id);

            if (customer == null)
                return View(new List<Entry>());

            LoadLookups(customer.Id, userId: user.Id);

            List<Entry> entries = apiClient.GetList<Entry>("Entry")
                .Where(e => e.CustomerId == customer.Id &&
                            e.Date.Date < DateTime.Today)
                .OrderByDescending(e => e.Date)
                .ToList();

            return View(entries);
        }

        public override IActionResult Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            List<Customer> customers =
                apiClient.GetList<Customer>("Customer");

            Customer? customer = customers
                .FirstOrDefault(c => c.UserId == user.Id);

            ViewBag.Title = "Create an Entry";

            LoadLookups(customer?.Id, userId: user.Id);

            return View(new Entry
            {
                Date = DateTime.Today,
                Quantity = 1,
                Meal = "Breakfast",
                CustomerId = customer?.Id ?? Guid.Empty
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Create(Entry entry, bool rollback = false)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            List<Customer> customers = apiClient.GetList<Customer>("Customer")
                .Where(c => c.UserId == user.Id)
                .ToList();

            if (!customers.Any(c => c.Id == entry.CustomerId))
            {
                ViewBag.Title = "Create an Entry";
                ViewBag.Error = "Select one of your customers.";
                LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                return View(entry);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Create an Entry";
                LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                return View(entry);
            }

            try
            {
                var response = apiClient.Post<Entry>(entry, "Entry");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Unable to create entry.";
                    LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                    return View(entry);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                return View(entry);
            }
        }

        public override IActionResult Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            Entry? entry = apiClient.GetItem<Entry>("Entry", id);

            if (entry == null)
                return NotFound();

            List<Customer> customers =
                apiClient.GetList<Customer>("Customer");

            if (!customers.Any(c =>
                c.Id == entry.CustomerId && c.UserId == user.Id))
                return NotFound();

            ViewBag.Title = "Edit an Entry";

            LoadLookups(entry.CustomerId, entry.FoodId, user.Id);

            return View(entry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Edit(Guid id, Entry entry, bool rollback = false)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            try
            {
                if (id == Guid.Empty)
                    id = entry.Id;

                entry.Id = id;

                List<Customer> customers = apiClient.GetList<Customer>("Customer")
                    .Where(c => c.UserId == user.Id)
                    .ToList();

                if (!customers.Any(c => c.Id == entry.CustomerId))
                {
                    ViewBag.Title = "Edit an Entry";
                    ViewBag.Error = "Select one of your customers.";
                    LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                    return View(entry);
                }

                var response = apiClient.Put<Entry>(
                    entry, "Entry", id);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Unable to update entry.";
                    LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                    return View(entry);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                return View(entry);
            }
        }

        public override IActionResult Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            Entry? entry = apiClient.GetItem<Entry>("Entry", id);

            if (entry == null)
                return NotFound();

            List<Customer> customers =
                apiClient.GetList<Customer>("Customer");

            if (!customers.Any(c =>
                c.Id == entry.CustomerId && c.UserId == user.Id))
                return NotFound();

            ViewBag.Title = "Delete an Entry";

            LoadLookups(entry.CustomerId, entry.FoodId, user.Id);

            return View(entry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Delete(Guid id, Entry entry, bool rollback = false)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = CurrentUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            try
            {
                if (id == Guid.Empty)
                    id = entry.Id;

                Entry? existing = apiClient.GetItem<Entry>("Entry", id);

                if (existing == null)
                    return NotFound();

                List<Customer> customers =
                    apiClient.GetList<Customer>("Customer");

                if (!customers.Any(c =>
                    c.Id == existing.CustomerId && c.UserId == user.Id))
                    return NotFound();

                var response = apiClient.Delete("Entry", id);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Unable to delete entry.";
                    LoadLookups(existing.CustomerId, existing.FoodId, user.Id);
                    return View(existing);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                LoadLookups(entry.CustomerId, entry.FoodId, user.Id);
                return View(entry);
            }
        }
    }
}
