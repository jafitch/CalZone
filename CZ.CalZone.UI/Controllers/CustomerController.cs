using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerManager customerManager;
        private readonly UserManager userManager;

        public CustomerController(DbContextOptions<CalZoneEntities> options, ILogger<CustomerManager> logger, UserManager userManager)
        {
            customerManager = new CustomerManager(options, logger);
            this.userManager = userManager;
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

        private async Task LoadUsersAsync(Guid? selectedId = null)
        {
            List<User> users = await userManager.LoadAsync();
            ViewBag.UserId = new SelectList(users, "Id", "Username", selectedId);
        }

        public async Task<IActionResult> Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "List of Customers";
            return View(await customerManager.LoadAsync());
        }

        public async Task<ActionResult> Details(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Customer Details";
            tblCustomer row = await customerManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            return View(customerManager.Map<tblCustomer, Customer>(row));
        }

        public async Task<ActionResult> Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Create a Customer";
            await LoadUsersAsync();
            return View(new Customer { Birthdate = DateTime.Today.AddYears(-20) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                await customerManager.InsertAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Create a Customer";
                ViewBag.Error = ex.Message;
                await LoadUsersAsync(customer.UserId);
                return View(customer);
            }
        }

        public async Task<ActionResult> Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Edit a Customer";
            tblCustomer row = await customerManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            Customer customer = customerManager.Map<tblCustomer, Customer>(row);
            await LoadUsersAsync(customer.UserId);
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Guid id, Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                customer.Id = id;
                await customerManager.UpdateAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Edit a Customer";
                ViewBag.Error = ex.Message;
                await LoadUsersAsync(customer.UserId);
                return View(customer);
            }
        }

        public async Task<ActionResult> Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Delete a Customer";
            tblCustomer row = await customerManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            return View(customerManager.Map<tblCustomer, Customer>(row));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, Customer customer)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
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
