using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager userManager;
        private readonly CustomerManager customerManager;

        public UserController(UserManager userManager, DbContextOptions<CalZoneEntities> options, ILogger<CustomerManager> logger)
        {
            this.userManager = userManager;
            this.customerManager = new CustomerManager(options, logger);
        }

        private ActionResult? EnsureAuthenticated()
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(Login), "User",
                    new { returnUrl = $"{Request.Path}{Request.QueryString}" });
            }

            return null;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext?.Session.SetObject("user", null!);
            HttpContext?.Session.SetString("username", string.Empty);
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            TempData["returnurl"] = returnUrl;
            ViewBag.Title = "Login";
            return View(new User());
        }

        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            ViewBag.Title = "Login";

            if (string.IsNullOrWhiteSpace(user.Username))
            {
                ViewBag.Error = "Enter your username.";
                return View(user);
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                ViewBag.Error = "Enter your password.";
                return View(user);
            }

            try
            {
                bool result = await userManager.Login(user);
                if (!result)
                {
                    ViewBag.Title = "Login";
                    ViewBag.Error = "Invalid username or password.";
                    return View(user);
                }
                var customers = await customerManager.LoadAsync();
                var customer = customers.FirstOrDefault(c => c.UserId == user.Id);

                // Assign CustomerID to TempData
                if (customer != null && customer.Id != null)
                {
                    TempData["customerid"] = customer.Id.ToString();
                    HttpContext?.Session.SetString("customerid", customer.Id.ToString());
                }
                else
                {
                    TempData["customerid"] = null;
                }

                HttpContext?.Session.SetObject("user", user);
                HttpContext?.Session.SetString("username", user.Username);

                // Redirect to customer creation if customer doesn't exist
                if (customer == null || customer.Id == null)
                {
                    return RedirectToAction(nameof(CustomerController.Create), "Customer");
                }

                if (TempData?["returnurl"] != null)
                {
                    return Redirect(TempData["returnurl"]?.ToString()!);
                }

                return RedirectToAction(nameof(Index), "Entry");
            }
            catch (LoginFailureException)
            {
                ViewBag.Error = "Invalid username or password.";
                return View(user);
            }
            catch (Exception)
            {
                ViewBag.Error = "Unkown error. Please contact support.";
                return View(user);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user, string confirmPassword)
        {
            ViewBag.Title = "Create account";
            try
            {
                if (string.IsNullOrWhiteSpace(user.Username))
                {
                    ViewBag.Error = "Enter a username.";
                    return View(user);
                }

                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    ViewBag.Error = "Enter a password.";
                    return View(user);
                }

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ViewBag.Error = "Confirm your password.";
                    return View(user);
                }

                if (user.Password != confirmPassword)
                {
                    ViewBag.Error = "Passwords don’t match. Please try again.";
                    return View(user);
                }

                user.Password = UserManager.GetHash(user.Password);
                await userManager.InsertAsync(user);
                ViewBag.Message = "Account created. You can log in now.";
                return View(nameof(Login), new User { Username = user.Username });
            }
            catch (Exception)
            {
                ViewBag.Error = "Unkown error. Please contact support";
                return View(user);
            }
        }

        public async Task<ActionResult> Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Users";
            return View(await userManager.LoadAsync());
        }

        public async Task<ActionResult> Details(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "User Details";
            tblUser row = await userManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            User user = userManager.Map<tblUser, User>(row);
            user.Password = string.Empty;
            return View(user);
        }

        public ActionResult Create()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Create a User";
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(User user)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                user.Password = UserManager.GetHash(user.Password);
                await userManager.InsertAsync(user);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Create a User";
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }

        public async Task<ActionResult> Edit(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Edit a User";
            tblUser row = await userManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            User user = userManager.Map<tblUser, User>(row);
            user.Password = string.Empty;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Guid id, User user)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                user.Id = id;
                if (!string.IsNullOrWhiteSpace(user.Password))
                {
                    user.Password = UserManager.GetHash(user.Password);
                }
                else
                {
                    tblUser existing = await userManager.LoadByIdAsync(id);
                    user.Password = existing.Password;
                }

                await userManager.UpdateAsync(user);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Edit a User";
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }

        public async Task<ActionResult> Delete(Guid id)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            ViewBag.Title = "Delete a User";
            tblUser row = await userManager.LoadByIdAsync(id);
            if (row == null) return NotFound();

            User user = userManager.Map<tblUser, User>(row);
            user.Password = string.Empty;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, User user)
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            try
            {
                await userManager.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Delete a User";
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }
    }
}
