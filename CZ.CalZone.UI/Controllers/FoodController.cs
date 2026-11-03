using CZ.CalZone.PL.Data;
using CZ.CalZone.PL.Entities;
using FVTC.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CZ.CalZone.UI.Controllers
{
    public class FoodController : GenericController<Food>
    {

        public FoodController(ApiClient httpClient,
                                  ILogger<GenericController<Food>> logger)
                                  : base(httpClient, logger)
        { }

        public Task<IEnumerable<Food>> GetFoods()
        {
            IEnumerable<Food> foods = apiClient.GetList<Food>("Food");
            return Task.FromResult(foods);
        }
    }
}
