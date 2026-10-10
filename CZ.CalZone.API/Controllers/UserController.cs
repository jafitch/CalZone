namespace CZ.CalZone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : GenericController<User, UserManager, CalZoneEntities>
    {
        public UserController(ILogger<UserController> logger, DbContextOptions<CalZoneEntities> options) : base(logger, options)
        {
        }
    }
}
