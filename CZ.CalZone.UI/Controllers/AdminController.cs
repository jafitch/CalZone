using CZ.CalZone.UI.Models;
using CZ.CalZone.UI.ViewModels;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net.Http.Headers;

namespace CZ.CalZone.UI.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApiClient apiClient;
        private readonly ILogger<AdminController> logger;

        public AdminController(ApiClient apiClient, ILogger<AdminController> logger)
        {
            this.apiClient = apiClient;
            this.logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string? token = context.HttpContext.Session.GetString("jwt");
            if (!string.IsNullOrEmpty(token))
            {
                apiClient.Token = token;
                apiClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            IActionResult? denied = RequireAdmin();
            if (denied != null)
                return denied;

            var model = new AdminDashboard();

            try
            {
                List<User> users = apiClient.GetList<User>("User");
                List<Customer> customers = apiClient.GetList<Customer>("Customer");
                List<Food> foods = apiClient.GetList<Food>("Food");
                List<Entry> entries = apiClient.GetList<Entry>("Entry");

                Dictionary<Guid, Food> foodLookup = foods.ToDictionary(f => f.Id);
                Dictionary<Guid, Customer> customerLookup = customers.ToDictionary(c => c.Id);
                DateTime today = DateTime.Today;
                List<Entry> todaysEntries = entries.Where(e => e.Date.Date == today).ToList();

                model.UserCount = users.Count;
                model.CustomerCount = customers.Count;
                model.FoodCount = foods.Count;
                model.EntryCount = entries.Count;
                model.EntriesToday = todaysEntries.Count;
                model.CustomersActiveToday = todaysEntries.Select(e => e.CustomerId).Distinct().Count();
                model.CaloriesToday = todaysEntries.Sum(e => CaloriesFor(e, foodLookup));

                model.RecentEntries = entries
                    .OrderByDescending(e => e.Date)
                    .ThenBy(e => e.Meal)
                    .Take(10)
                    .Select(e =>
                    {
                        customerLookup.TryGetValue(e.CustomerId, out Customer? customer);
                        foodLookup.TryGetValue(e.FoodId, out Food? food);
                        return new AdminRecentEntry
                        {
                            CustomerName = customer == null
                                ? "Unknown customer"
                                : $"{customer.FirstName} {customer.LastName}",
                            FoodName = food == null
                                ? "Food unavailable"
                                : $"{food.ProductBrand} {food.Description}".Trim(),
                            Meal = e.Meal,
                            Date = e.Date,
                            Quantity = e.Quantity,
                            Calories = CaloriesFor(e, foodLookup)
                        };
                    })
                    .ToList();

                model.Customers = customers
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .Select(c => new AdminCustomerRow
                    {
                        Id = c.Id,
                        Name = $"{c.FirstName} {c.LastName}",
                        Email = c.Email,
                        DailyGoal = DailyGoal(c),
                        EntriesToday = todaysEntries.Count(e => e.CustomerId == c.Id)
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Admin dashboard failed to load");
                model.Error = "Couldn't load the kitchen overview. Make sure the API is running.";
            }

            if (TempData["Error"] is string error)
                model.Error = error;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomer(Guid id)
        {
            IActionResult? denied = RequireAdmin();
            if (denied != null)
                return denied;

            try
            {
                HttpResponseMessage response = apiClient.Delete("Customer", id);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Couldn't delete that customer.";
                }
                else if (string.Equals(HttpContext.Session.GetString("customerid"), id.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    HttpContext.Session.Remove("customerid");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Admin failed to delete customer {CustomerId}", id);
                TempData["Error"] = "Couldn't delete that customer.";
            }

            return RedirectToAction(nameof(Index));
        }

        private IActionResult? RequireAdmin()
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(UserController.Login), "User",
                    new { returnUrl = $"{Request.Path}{Request.QueryString}" });
            }

            string? username = HttpContext.Session.GetString("username");
            if (!string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction(nameof(EntryController.Index), "Entry");

            return null;
        }

        private static double CaloriesFor(Entry entry, Dictionary<Guid, Food> foods)
        {
            foods.TryGetValue(entry.FoodId, out Food? food);
            return (food?.Calories ?? 0) * entry.Quantity;
        }

        private static double? DailyGoal(Customer customer)
        {
            try
            {
                double goal = customer.DailyCaloricIntake;
                return goal > 0 ? goal : null;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}
