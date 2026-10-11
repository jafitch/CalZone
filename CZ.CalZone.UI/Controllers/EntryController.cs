using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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

        public async Task<ActionResult> Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Food Entries";
            await LoadLookupsAsync();
            return View(await entryManager.LoadAsync());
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
