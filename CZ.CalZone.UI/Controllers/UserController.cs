using CZ.CalZone.PL.Entities;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CZ.CalZone.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager userManager;

        public UserController(UserManager userManager)
        {
            this.userManager = userManager;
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
            try
            {
                bool result = await userManager.Login(user);
                if (!result)
                {
                    ViewBag.Title = "Login";
                    ViewBag.Error = "Invalid username or password.";
                    return View(user);
                }

                HttpContext?.Session.SetObject("user", user);
                HttpContext?.Session.SetString("username", user.Username);

                if (TempData?["returnurl"] != null)
                {
                    return Redirect(TempData["returnurl"]?.ToString()!);
                }

                return RedirectToAction(nameof(Index), "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Login";
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user, string confirmPassword)
        {
            ViewBag.Title = "Login";
            try
            {
                if (string.IsNullOrWhiteSpace(user.Password) || user.Password != confirmPassword)
                {
                    ViewBag.Error = "Password and confirm password must match.";
                    return View(nameof(Login), user);
                }

                user.Password = UserManager.GetHash(user.Password);
                await userManager.InsertAsync(user);
                ViewBag.Message = "Account created. You can log in now.";
                return View(nameof(Login), new User { Username = user.Username });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(nameof(Login), user);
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
