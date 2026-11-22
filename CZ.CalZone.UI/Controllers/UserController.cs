using CZ.CalZone.BL.Models;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CZ.CalZone.UI.Controllers
{
    public class UserController : GenericController<User>
    {
        public UserController(
            ApiClient httpClient,
            ILogger<GenericController<User>> logger)
            : base(httpClient, logger)
        {
        }

        public override IActionResult Index()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            User? signedIn = CurrentUser();
            if (signedIn == null)
                return RedirectToAction(nameof(Login));

            try
            {
                ViewBag.Title = "List of Users";
                List<User> users = apiClient.GetList<User>("User")
                    .Where(u => u.Id == signedIn.Id)
                    .ToList();
                return View(users);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<User>());
            }
        }

        public override IActionResult Details(Guid id)
        {
            User? user = FindOwnUser(id);
            if (user == null)
                return OwnUserMissing();

            ViewBag.Title = "Details for User";
            return View(user);
        }

        public override IActionResult Edit(Guid id)
        {
            User? user = FindOwnUser(id);
            if (user == null)
                return OwnUserMissing();

            ViewBag.Title = "Edit for User";
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Edit(Guid id, User user, bool rollback = false)
        {
            if (FindOwnUser(id) == null)
                return OwnUserMissing();

            return base.Edit(id, user, rollback);
        }

        public override IActionResult Delete(Guid id)
        {
            User? user = FindOwnUser(id);
            if (user == null)
                return OwnUserMissing();

            ViewBag.Title = "Delete for User";
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override IActionResult Delete(Guid id, User user, bool rollback = false)
        {
            if (FindOwnUser(id) == null)
                return OwnUserMissing();

            return base.Delete(id, user, rollback);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user, string confirmPassword)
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

                if (user.Password != confirmPassword)
                {
                    ViewBag.Error = "Passwords don't match.";
                    return View(user);
                }

                // Send registration request to API
                var response = apiClient.Post<User>(user, "User/Register");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = response.StatusCode == HttpStatusCode.Conflict
                        ? "That username is already taken."
                        : "Unable to create account.";
                    return View(user);
                }

                apiClient.ClearToken();
                apiClient.DefaultRequestHeaders.Authorization = null;
                HttpStatusCode signIn = apiClient.Authenticate(user.Username, user.Password);
                if (signIn != HttpStatusCode.OK || apiClient.loggedInUser == null)
                {
                    ViewBag.Error = "Account created, but sign-in failed. Please log in.";
                    return View(nameof(Login), new User { Username = user.Username });
                }

                SignIn();
                return RedirectToAction(nameof(CustomerController.Create), "Customer");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }

        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            TempData["returnurl"] = returnUrl;
            ViewBag.Title = "Login";

            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(User user)
        {
            ViewBag.Title = "Login";

            try
            {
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

                // Authenticate using the API
                apiClient.ClearToken();
                apiClient.DefaultRequestHeaders.Authorization = null;
                HttpStatusCode result = apiClient.Authenticate(
                    user.Username,
                    user.Password);

                if (result != HttpStatusCode.OK || apiClient.loggedInUser == null)
                {
                    ViewBag.Error = "Invalid username or password.";
                    return View(user);
                }

                SignIn();

                string? returnUrl = TempData["returnurl"]?.ToString();

                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                if (string.Equals(apiClient.loggedInUser.Username, "admin", StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction(nameof(AdminController.Index), "Admin");

                return RedirectToAction(nameof(Index), "Entry");
            }
            catch (Exception)
            {
                ViewBag.Error = "Unknown error. Please contact support.";
                return View(user);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            HttpContext.Session.Remove("username");
            HttpContext.Session.Remove("jwt");
            HttpContext.Session.Remove("customerid");

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        private User? FindOwnUser(Guid id)
        {
            if (EnsureAuthenticated() != null)
                return null;

            User? signedIn = CurrentUser();
            if (signedIn == null || signedIn.Id != id)
                return null;

            return apiClient.GetItem<User>("User", id);
        }

        private IActionResult OwnUserMissing()
        {
            ActionResult? auth = EnsureAuthenticated();
            if (auth != null) return auth;

            return NotFound();
        }

        private void SignIn()
        {
            User signedIn = apiClient.loggedInUser;
            signedIn.Password = string.Empty;

            HttpContext.Session.SetObject("user", signedIn);
            HttpContext.Session.SetString("username", signedIn.Username);
            HttpContext.Session.SetString("jwt", apiClient.Token);
            try
            {
                 List<Customer> customers = apiClient.GetList<Customer>("Customer")
                .Where(c => c.UserId == signedIn.Id)
                .ToList();

                    if (customers.Count > 0)
                    {
                        HttpContext.Session.SetString("customerid", customers[0].Id.ToString());
                    }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                // For now, we will just ignore it to avoid crashing the login process
                Console.WriteLine($"Error retrieving customer: {ex.Message}");
            }
        }
    }
} 