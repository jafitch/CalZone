using CZ.CalZone.API.Models;
using CZ.CalZone.API.Services;

namespace CZ.CalZone.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : GenericController<User, UserManager, CalZoneEntities>
{
    private IUserService _userService;
    private readonly ILogger<UserController> logger;
    private readonly DbContextOptions<CalZoneEntities> options;

    public UserController(IUserService userService,
                      ILogger<UserController> logger,
                      DbContextOptions<CalZoneEntities> options) : base(logger, options)
    {
        this._userService = userService;
        this.options = options;
        this.logger = logger;
    }

    /// <summary>
    /// Used to authenticate a user
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            var response = _userService.Authenticate(model);

            if (response == null)
            {
                logger.LogWarning("Authentication unsuccessful for {Username}", model.Username);
                return BadRequest(new { message = "Username or password is incorrect" });
            }
            logger.LogWarning("Authentication successful for {Username}", model.Username);
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            try
            {
                if (user == null ||
                    string.IsNullOrWhiteSpace(user.Username) ||
                    string.IsNullOrWhiteSpace(user.Password))
                {
                    return BadRequest(new { message = "Username and password are required." });
                }

                var manager = new UserManager(options, logger);
                bool usernameTaken = (await manager.LoadAsync())
                    .Any(u => u.Username == user.Username);

                if (usernameTaken)
                    return Conflict(new { message = "That username is already taken." });

                Guid id = await manager.InsertAsync(user);
                if (id == Guid.Empty)
                    return Conflict(new { message = "That username is already taken." });

                return Ok(new Dictionary<string, string> { ["id"] = id.ToString() });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Registration failed for {Username}", user?.Username);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }
}
