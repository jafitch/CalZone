namespace CZ.CalZone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntryController : GenericController<Entry, EntryManager, CalZoneEntities>
    {
        public EntryController(ILogger<EntryController> logger, DbContextOptions<CalZoneEntities> options) : base(logger, options)
        {
        }
    }
}
