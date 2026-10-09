namespace CZ.CalZone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : GenericController<Customer, CustomerManager, CalZoneEntities>
    {
        public CustomerController(ILogger<CustomerController> logger, DbContextOptions<CalZoneEntities> options) : base(logger, options)
        {
        }
    }
}
