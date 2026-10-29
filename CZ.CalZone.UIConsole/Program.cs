using CZ.CalZone.BL.Models;
using FVTC.Utility;
using Newtonsoft.Json;

internal class UIProgram
{
    private static async Task Main(string[] args)
    {
        //Local API address
        string apiAddress = "https://localhost:7213/api/";
        //Remote API address
        //string apiAddress = "https://bigprojectapi-.azurewebsites.net/api/";
        ApiClient apiClient = new ApiClient(apiAddress);

        try
        {
            string operation = DrawMenu();

            while (operation != "x")
            {
                switch (operation)
                {
                    case "a":
                        //Auth Test Pass
                        try
                        {
                            var result = apiClient.Authenticate("admin", "admin");
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate: {result}");
                            Console.WriteLine($"Token: {apiClient.Token}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "b":
                        //Auth Test Fail
                        try
                        {
                            var result = apiClient.Authenticate("admin", "wrongpass");
                            Console.WriteLine($"Authenticate: {result}");
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "c":
                        //Load Users
                        getUsers(apiClient);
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

                            List<int> idList = new List<int> { 1003, 1004, 1005, 1008};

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
                    case "e":
                        //Load Customers
                        getCustomers(apiClient);
                        break;
                    case "f":
                        //Load Foods
                        getFoods(apiClient);
                        break;
                    case "g":
                        //Load Entries
                        getEntries(apiClient);
                        break;
                    case "h":
                        //Test that api auth works by attempting to insert a new user into the database after authenticating.
                        try
                        {
                            User newUser = new User
                            {
                                Username = "testuser",
                                Password = "testpassword"
                            };
                            var userResponse = apiClient.Post<User>(newUser, "User");
                            var userResult = userResponse.Content.ReadAsStringAsync().Result;
                            Console.WriteLine($"User created: {userResult}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"An error occurred: {ex.Message}");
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
        Console.WriteLine("Load Users (c)");
        Console.WriteLine("FDC API Test (d)");
        Console.WriteLine("Load Customers (e)");
        Console.WriteLine("Load Foods (f)");
        Console.WriteLine("Load Entries (g)");
        Console.WriteLine("Auth Test (h)");
        Console.WriteLine("Exit (x)");

        string operation = Console.ReadLine()!;
        return operation;
    }

    private static void getUsers(ApiClient apiClient)
    {
        getEntities<User>(apiClient, "Username");
    }

    private static void getCustomers(ApiClient apiClient)
    {
        getEntities<Customer>(apiClient, "FirstName");
    }

    private static void getFoods(ApiClient apiClient)
    {
        getEntities<Food>(apiClient, "Description");
    }

    private static void getEntries(ApiClient apiClient)
    {
        getEntities<Entry>(apiClient, "Date");
    }

    private static void getEntities<T>(ApiClient apiClient, string displayField)
    {
        try
        {
            var entities = apiClient.GetList<T>(typeof(T).Name);
            entities.ForEach(e => Console.WriteLine(e?.GetType().GetProperty(displayField)?.GetValue(e, null)?.ToString()));
            Console.WriteLine();
            //Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}