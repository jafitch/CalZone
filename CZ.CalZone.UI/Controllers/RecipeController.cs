using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class RecipeController : GenericController<Recipe>
    {

        public RecipeController(ApiClient httpClient,
                                  ILogger<GenericController<Recipe>> logger)
                                  : base(httpClient, logger)
        { }

        public Task<IEnumerable<Recipe>> GetRecipes()
        {
            IEnumerable<Recipe> recipes = apiClient.GetList<Recipe>("Recipe");
            return Task.FromResult(recipes);
        }
    }
}
