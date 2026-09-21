using CZ.CalZone.PL.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add a service to the project.
builder.Services.AddDbContext<CalZoneEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CalZoneConnection"), builder =>
    {
        builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    })
);

var app = builder.Build();

app.Run();

