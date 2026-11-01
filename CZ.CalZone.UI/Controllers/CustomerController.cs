using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerManager customerManager;

        private User? GetLoggedInUser()
        {
            return HttpContext?.Session.GetObject<User>("user");
        }

        public CustomerController(DbContextOptions<CalZoneEntities> options, ILogger<CustomerManager> logger)
        {
            customerManager = new CustomerManager(options, logger);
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

        public async Task<IActionResult> Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            ViewBag.Title = "List of Customers";
            
            var customers = await customerManager.LoadAsync();
            return View(customers.Where(c=> c.UserId == user.Id).ToList());
        }

        public async Task<ActionResult> Details(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            tblCustomer row = await customerManager.LoadByIdAsync(id);
            if (row == null || row.UserId != user.Id) return NotFound();

            ViewBag.Title = "Customer Details";

            return View(customerManager.Map<tblCustomer, Customer>(row));
        }

        public async Task<ActionResult> Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction("Login", "User");
            
            ViewBag.Title = "Create a Customer";

            return View(new Customer
            {
                UserId = user.Id
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;
            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction("Login", "User");

            try
            {
                customer.UserId = user.Id;

                await customerManager.InsertAsync(customer);
                return RedirectToAction("Index", "Entry");
            }

            catch (Exception ex)
            {
                ViewBag.Title = "Create a Customer";
                ViewBag.Error = ex.Message;
                return View(customer);
            }
        }

        public async Task<ActionResult> Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            tblCustomer row = await customerManager.LoadByIdAsync(id);

            if (row == null || row.UserId != user.Id) return NotFound();

            ViewBag.Title = "Edit a Customer";
           

            Customer customer = customerManager.Map<tblCustomer, Customer>(row);
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Guid id, Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            try
            {
                tblCustomer? existing = await customerManager.LoadByIdAsync(id);
                if (existing == null || existing.UserId != user.Id) return NotFound();
                customer.Id = id;
                customer.UserId = user.Id;

                await customerManager.UpdateAsync(customer);

                return RedirectToAction("Index","Entry");
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Edit a Customer";
                ViewBag.Error = ex.Message;
                return View(customer);
            }
        }

        public async Task<ActionResult> Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null) return RedirectToAction(nameof(UserController.Login), "User");

            tblCustomer row = await customerManager.LoadByIdAsync(id);
            if (row == null || row.UserId != user.Id) return NotFound();

            ViewBag.Title = "Delete a Customer";
            return View(customerManager.Map<tblCustomer, Customer>(row));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? user = GetLoggedInUser();
            if (user == null)
                return RedirectToAction(nameof(UserController.Login), "User");

            try
            {
                tblCustomer? existing = await customerManager.LoadByIdAsync(id);

                if (existing == null || existing.UserId != user.Id) return NotFound();
                await customerManager.DeleteAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Delete a Customer";
                ViewBag.Error = ex.Message;
                return View(customer);
            }
        }
    }
}
