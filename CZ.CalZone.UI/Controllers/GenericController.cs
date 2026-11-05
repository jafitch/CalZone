using CZ.CalZone.BL.Models;
using CZ.CalZone.UI.Extensions;
using CZ.CalZone.UI.Models;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;

namespace CZ.CalZone.UI.Controllers
{
    public class GenericController<T> : Controller where T : class
    {
        private readonly ILogger<GenericController<T>>? logger;
        protected ApiClient apiClient;

        public GenericController(
            ApiClient apiClient,
            ILogger<GenericController<T>> logger)
        {
            this.logger = logger;
            this.apiClient = apiClient;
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

        protected ActionResult? EnsureAuthenticated()
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return RedirectToAction(nameof(UserController.Login), "User",
                    new { returnUrl = $"{Request.Path}{Request.QueryString}" });
            }

            return null;
        }

        protected User? CurrentUser()
        {
            User? user = HttpContext?.Session.GetObject<User>("user");
            if (user == null)
                return null;

            if (user.Id == Guid.Empty && !string.IsNullOrWhiteSpace(user.Username))
            {
                User? match = apiClient.GetList<User>("User")
                    .FirstOrDefault(u => u.Username == user.Username);
                if (match != null)
                {
                    user.Id = match.Id;
                    HttpContext.Session.SetObject("user", user);
                }
            }

            return user;
        }

        public virtual IActionResult Index()
        {
            try
            {
                ViewBag.Title = "List of " + typeof(T).Name + "s";
                var entities = apiClient.GetList<T>(typeof(T).Name);
                return View(entities);
            }
            catch (Exception ex)
            {

                ViewBag.Error = ex.Message;
                return View(new List<T>());
            }
        }


        public virtual IActionResult Details(Guid id)
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;
            ViewBag.Title = methodname + " for " + typeof(T).Name;
            var entity = apiClient.GetItem<T>(typeof(T).Name, id);
            return View(entity);

        }

        public virtual IActionResult Create()
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;
            ViewBag.Title = methodname + " for " + typeof(T).Name;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Create(T entity, bool rollback = false)
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;

            try
            {
                ViewBag.Title = methodname + " for " + typeof(T).Name;
                var response = apiClient.Post<T>(entity, typeof(T).Name);
                var result = response.Content.ReadAsStringAsync().Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = methodname + " for " + typeof(T).Name;
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        public virtual IActionResult Edit(Guid id)
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;
            ViewBag.Title = methodname + " for " + typeof(T).Name;
            var entity = apiClient.GetItem<T>(typeof(T).Name, id);
            return View(entity);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Edit(Guid id, T entity, bool rollback = false)
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;

            try
            {
                ViewBag.Title = methodname + " for " + typeof(T).Name;
                var response = apiClient.Put<T>(entity, typeof(T).Name, id);
                var result = response.Content.ReadAsStringAsync().Result;

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Title = methodname + " for " + typeof(T).Name;
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        public virtual IActionResult Delete(Guid id)
        {
            string methodname = MethodBase.GetCurrentMethod()!.Name;
            ViewBag.Title = methodname + " for " + typeof(T).Name;
            var entity = apiClient.GetItem<T>(typeof(T).Name, id);
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Delete(Guid id, T entity, bool rollback = false)
        {
            try
            {
                var response = apiClient.Delete(typeof(T).Name, id);
                var result = response.Content.ReadAsStringAsync().Result;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }


    }
}
