using CZ.CalZone.BL;
using CZ.CalZone.PL.Data;
using CZ.CalZone.UI.Controllers;
using FVTC.Utility;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddLogging();

builder.Services.AddHttpClient();
builder.Services.AddTransient(_ => new ApiClient("https://localhost:7213/api/"));

// Register database context and UserManager
var connectionString = builder.Configuration.GetConnectionString("CalZoneConnection");
builder.Services.AddDbContext<CalZoneEntities>(options =>
    options.UseSqlServer(connectionString)
           .UseLazyLoadingProxies());

//builder.Services.AddScoped<UserManager>();
//builder.Services.AddHttpClient<UserController>(client => {
//    client.BaseAddress = new Uri("https://localhost:7213/api/");  // your API's URL
//}); 

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(1000);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
