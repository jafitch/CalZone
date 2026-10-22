namespace CZ.CalZone.API.Services;

using CZ.CalZone.API.Helpers;
using CZ.CalZone.API.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public interface IUserService
{
    AuthenticateResponse Authenticate(AuthenticateRequest model);
    Task<IEnumerable<User>> GetAll();
    Task<User> GetById(Guid id);
}

public class UserService : IUserService
{
    List<User> _users;

    private readonly AppSettings _appSettings;
    private readonly DbContextOptions<CalZoneEntities> dbOptions;
    private readonly ILogger<UserService> logger;

    public UserService(ILogger<UserService> logger,
                       IOptions<AppSettings> appSettings,
                       DbContextOptions<CalZoneEntities> options)
    {
        this.logger = logger;
        _appSettings = appSettings.Value;
        dbOptions = options;

    }

    public AuthenticateResponse Authenticate(AuthenticateRequest model)
    {
        var user = new UserManager(dbOptions)
                        .LoadAsync()
                        .Result
                        .SingleOrDefault(x => x.Username == model.Username 
                                        && x.Password == UserManager.GetHash(model.Password));

        // return null if user not found
        if (user == null) return null;

        // Auth succesful, generate JWT token
        var token = GenerateJwtToken(user);

        return new AuthenticateResponse(user, token);
    }

    private string GenerateJwtToken(User user)
    {
        // Generate a token which is valid for 1 week
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim("id", user.Id.ToString()) }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        logger?.LogWarning("Token generated for user {Username} with id {Id}", user.Username, user.Id);
        return tokenHandler.WriteToken(token);
    }

    public async Task<IEnumerable<User>> GetAll()
    {
        _users = new UserManager(dbOptions).LoadAsync().Result;
        return _users;
    }

    public async Task<User> GetById(Guid id)
    {
        return new UserManager(dbOptions).LoadAsync().Result.FirstOrDefault(x => x.Id == id);
    }
}
