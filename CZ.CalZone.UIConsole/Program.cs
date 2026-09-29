using CZ.CalZone.BL;
using CZ.CalZone.BL.Models;
using CZ.CalZone.PL.Data;
using FVTC.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

internal class UIProgram
{
    //Temp variables for before the API is implemented
    private static IConfigurationRoot? configuration;
    private static DbContextOptions<CalZoneEntities>? options;
    private static ILogger? logger;
    //End of temp variables

    private static async Task Main(string[] args)
    {
        //Temp code for before the API is implemented
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json");

        configuration = builder.Build();

        options = new DbContextOptionsBuilder<CalZoneEntities>()
            .UseSqlServer(configuration.GetConnectionString("CalZoneConnection"))
            .UseLazyLoadingProxies()
            .Options;

        //End of temp code

        try
        {
            string operation = DrawMenu();

            while (operation != "x")
            {
                switch (operation)
                {
                    case "a":
                        //Auth Test Pass
                        if (await new UserManager(options, logger).Login(new User { Username = "admin", Password = "admin" }))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Login successful.");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Login failed.");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "b":
                        //Auth Test Fail
                        try
                        {
                            bool loginResult = await new UserManager(options, logger).Login(new User { Username = "admin", Password = "wrongpassword" });
                            if (loginResult)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Login successful.");
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                        catch
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Login failed.");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "c":
                        //Load User
                        User user = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!;
                        if (user != null)
                        {
                            Console.WriteLine($"User: {user.Username}");
                        }
                        else
                        {
                            Console.WriteLine("No user found.");
                        }
                        break;
                    case "x":
                        //Exit
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
                operation = DrawMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static string DrawMenu()
    {
        Console.WriteLine("Select an operation:");
        Console.WriteLine("Auth Test Pass (a)");
        Console.WriteLine("Auth Test Fail (b)");
        Console.WriteLine("Load User (c)");
        Console.WriteLine("Exit (x)");

        string operation = Console.ReadLine()!;
        return operation;
    }
}