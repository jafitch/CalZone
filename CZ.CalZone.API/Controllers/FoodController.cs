namespace CZ.CalZone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : GenericController<Food, FoodManager, CalZoneEntities>
    {
        public FoodController(ILogger<FoodController> logger, DbContextOptions<CalZoneEntities> options) : base(logger, options)
        {
        }
    }
}
