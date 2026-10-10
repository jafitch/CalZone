using FVTC.Utility;
using CZ.CalZone.BL.Models;
using Newtonsoft.Json;

namespace CZ.CalZone.API.Controllers
{
    /// <summary>
    /// Controller specifically for USDA FoodData Central API integration
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class FoodDataController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ILogger<FoodDataController> _logger;

        public FoodDataController(IConfiguration config, ILogger<FoodDataController> logger)
        {
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Search USDA FoodData Central API by product name and brand owner
        /// </summary>
        /// <param name="query">Product name to search for</param>
        /// <param name="brandOwner">Brand owner/manufacturer name (optional)</param>
        /// <param name="pageNumber">Page number for pagination (default 1)</param>
        /// <returns>FoodData object containing search results with nutritional information</returns>
        [HttpGet("search")]
        public async Task<ActionResult<FoodData>> SearchFoodDataCentral(
            [FromQuery] string query,
            [FromQuery] string? brandOwner = null,
            [FromQuery] int pageNumber = 1)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest("Query parameter is required");
                }

                var baseUrl = _config["FoodDataCentral:BaseUrl"];
                var apiKey = _config["FoodDataCentral:ApiKey"];

                if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey))
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        "FoodData Central API configuration missing");
                }

                // Build the URI with query parameters (matching UIConsole approach)
                string queryAdjusted = query.Replace(" ", "%20");
                string brandOwnerParam = string.Empty;

                if (!string.IsNullOrWhiteSpace(brandOwner))
                {
                    string brandOwnerAdjusted = brandOwner.Replace(" ", "%20");
                    brandOwnerParam = $"&brandOwner={brandOwnerAdjusted}";
                }

                string requestUri = $"{baseUrl}/search?query={queryAdjusted}&dataType=Branded&pageSize=1&pageNumber={pageNumber}" +
                    $"&sortBy=dataType.keyword&sortOrder=asc{brandOwnerParam}&api_key={apiKey}";

                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync(requestUri);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // Deserialize response into FoodData object
                        var foodData = JsonConvert.DeserializeObject<FoodData>(responseString);
                        return Ok(foodData);
                    }
                    else
                    {
                        _logger.LogError($"FoodData Central API error: {response.StatusCode} - {responseString}");
                        return StatusCode((int)response.StatusCode,
                            new { error = "Error querying FoodData Central API", details = responseString });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in SearchFoodDataCentral: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }
    }
}