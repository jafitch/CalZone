namespace CZ.CalZone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : GenericController<Recipe, RecipeManager, CalZoneEntities>
    {
        public RecipeController(ILogger<RecipeController> logger, DbContextOptions<CalZoneEntities> options) : base(logger, options)
        {
        }
    }
}
