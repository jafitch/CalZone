using CZ.CalZone.UI.Controllers;
using FVTC.Utility;

public class CustomerController : GenericController<Customer>
{
    public CustomerController(ApiClient httpClient,
                               ILogger<GenericController<Customer>> logger)
                               : base(httpClient, logger)
    { }

    public override IActionResult Index()
    {
        ActionResult? auth = EnsureAuthenticated();
        if (auth != null) return auth;

        User? user = CurrentUser();
        if (user == null)
            return RedirectToAction(nameof(UserController.Login), "User");

        try
        {
            ViewBag.Title = "List of Customers";
            List<Customer> customers = apiClient.GetList<Customer>("Customer")
                .Where(c => c.UserId == user.Id)
                .ToList();
            return View(customers);
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<Customer>());
        }
    }

    public override IActionResult Details(Guid id)
    {
        Customer? customer = FindOwnCustomer(id);
        if (customer == null)
            return OwnCustomerMissing();

        ViewBag.Title = "Details for Customer";
        return View(customer);
    }

    public override IActionResult Edit(Guid id)
    {
        Customer? customer = FindOwnCustomer(id);
        if (customer == null)
            return OwnCustomerMissing();

        ViewBag.Title = "Edit for Customer";
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override IActionResult Edit(Guid id, Customer customer, bool rollback = false)
    {
        Customer? existing = FindOwnCustomer(id);
        if (existing == null)
            return OwnCustomerMissing();

        User? user = CurrentUser();
        customer.UserId = user!.Id;
        try
        {
            var response = apiClient.Put<Customer>(customer, "Customer", id);
            var result = response.Content.ReadAsStringAsync().Result;
            return RedirectToAction("Index", "Entry");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(customer);
        }
    }

    public override IActionResult Delete(Guid id)
    {
        Customer? customer = FindOwnCustomer(id);
        if (customer == null)
            return OwnCustomerMissing();

        ViewBag.Title = "Delete for Customer";
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override IActionResult Delete(Guid id, Customer customer, bool rollback = false)
    {
        if (FindOwnCustomer(id) == null)
            return OwnCustomerMissing();

        return base.Delete(id, customer, rollback);
    }

    public override IActionResult Create()
    {
        ActionResult? auth = EnsureAuthenticated();
        if (auth != null) return auth;


        return base.Create();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public override IActionResult Create(Customer customer, bool rollback = false)
    {
        ActionResult? auth = EnsureAuthenticated();
        if (auth != null) return auth;

        User? user = CurrentUser();
        if (user == null)
            return RedirectToAction(nameof(UserController.Login), "User");

        customer.UserId = user.Id;
        
        var baseResult = base.Create(customer, rollback);

        
        if (baseResult is RedirectToActionResult redirectResult && redirectResult.ActionName == nameof(Index))
        {
            return RedirectToAction("Index", "Entry");
        }

        return baseResult;
    }

    private Customer? FindOwnCustomer(Guid id)
    {
        ActionResult? auth = EnsureAuthenticated();
        if (auth != null)
            return null;

        User? user = CurrentUser();
        if (user == null)
            return null;

        Customer customer = apiClient.GetItem<Customer>("Customer", id);
        if (customer == null || customer.UserId != user.Id)
            return null;

        return customer;
    }

    private IActionResult OwnCustomerMissing()
    {
        ActionResult? auth = EnsureAuthenticated();
        if (auth != null) return auth;

        return NotFound();
    }
}