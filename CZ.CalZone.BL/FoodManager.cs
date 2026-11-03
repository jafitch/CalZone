namespace CZ.CalZone.BL
{
    public class FoodManager : GenericManager<tblFood>
    {
        public FoodManager(DbContextOptions<CalZoneEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Food food, bool rollback = false)
        {
            try
            {
                tblFood row = Map<Food, tblFood>(food);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Food food, bool rollback = false)
        {
            try
            {
                tblFood row = Map<Food, tblFood>(food);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public new async Task<Food?> LoadByIdAsync(Guid id)
        {
            tblFood? row = await base.LoadByIdAsync(id);
            if (row == null)
                return null;

            return Map<tblFood, Food>(row);
        }

        public async Task<List<Food>> LoadAsync()
        {
            try
            {
                List<Food> rows = new List<Food>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblFood, Food>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
