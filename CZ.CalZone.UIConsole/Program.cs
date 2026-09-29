using CZ.CalZone.BL;
using CZ.CalZone.BL.Models;
using CZ.CalZone.PL.Data;
using FVTC.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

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


        string apiAdress = "https://api.nal.usda.gov/fdc/v1/";
        ApiClient apiClient = new ApiClient(apiAdress);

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
                    case "d":
                        //FDC API test
                        HttpRequestMessage request = new();

                        //Request the query to search by
                        Console.WriteLine("Enter a search query:");
                        string query = Console.ReadLine()!;
                        string queryAdjusted = query.Replace(" ", "%20");

                        //Request the brand owner to search by (nullable)
                        Console.WriteLine("Enter a brand owner:");
                        string brandOwner = Console.ReadLine()!;
                        string brandOwnerAdjusted = brandOwner.Replace(" ", "%20");
                        request.RequestUri = new Uri($"https://api.nal.usda.gov/fdc/v1/foods/search?query={queryAdjusted}&dataType=Branded&pageSize=1&pageNumber=2&sortBy=dataType.keyword&sortOrder=asc&brandOwner={brandOwnerAdjusted}&api_key=fTzqE5B2NkdTKTKJrJvO1L27nEc8uR17xMdEMPX4");
                        request.Method = HttpMethod.Get;
                        HttpResponseMessage response = await apiClient.SendAsync(request);
                        var responseString = await response.Content.ReadAsStringAsync();

                        //Deserialize the response string into a FoodData object that contains the foods
                        FoodData foodData = JsonConvert.DeserializeObject<FoodData>(responseString)!;
                        var statusCode = response.StatusCode;

                        //Show the total hits and the description of the first food item in the response
                        Console.WriteLine($"Total Hits: {foodData.totalHits}");
                        foreach (var food in foodData.foods)
                        {
                            Console.WriteLine($"Description: {food.description}");
                            Console.WriteLine($"Brand Owner: {food.brandOwner}");

                            Console.WriteLine($"Nutrients:");

                            List<int> idList = new List<int> { 1003, 1004, 1005};

                            foreach (var nutrient in food.foodNutrients.Where(n => idList.Contains(n.nutrientId)))
                            {
                                Console.WriteLine($"\tNutrient Name: {nutrient.nutrientName}");
                                Console.WriteLine($"\tNutrient Number: {nutrient.nutrientNumber}");
                                Console.WriteLine($"\tUnit Name: {nutrient.unitName}");
                                Console.WriteLine();
                            }
                        }
                        //Console.WriteLine($"Status Code: {statusCode}");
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
        Console.WriteLine("FDC API Test (d)");
        Console.WriteLine("Show API Key (e)");
        Console.WriteLine("Exit (x)");

        string operation = Console.ReadLine()!;
        return operation;
    }
}