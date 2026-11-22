namespace CZ.CalZone.BL
{
    public class RecipeManager:GenericManager<tblRecipe>
    {
        public RecipeManager(DbContextOptions<CalZoneEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Recipe recipe, bool rollback = false)
        {
            try
            {
                tblRecipe row = Map<Recipe, tblRecipe>(recipe);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Recipe recipe, bool rollback = false)
        {
            try
            {
                tblRecipe row = Map<Recipe, tblRecipe>(recipe);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public new async Task<Recipe?> LoadByIdAsync(Guid id)
        {
            try
            {
                using (CalZoneEntities dc = new CalZoneEntities(options))
                {
                    tblRecipe? row = await dc.tblRecipes
                        .Include(r => r.User)
                        .FirstOrDefaultAsync(r => r.Id == id);

                    if (row == null)
                        return null;

                    Recipe recipe = Map<tblRecipe, Recipe>(row);
                    if (row.User != null)
                    {
                        recipe.User = Map<tblUser, User>(row.User);
                    }

                    return recipe;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Recipe>> LoadAsync()
        {
            try
            {
                List<Recipe> rows = new List<Recipe>();
                using (CalZoneEntities dc = new CalZoneEntities(options))
                {
                    List<tblRecipe> entities = await dc.tblRecipes
                        .Include(r => r.User)
                        .ToListAsync();

                    foreach (tblRecipe e in entities)
                    {
                        Recipe recipe = Map<tblRecipe, Recipe>(e);
                        if (e.User != null)
                        {
                            recipe.User = Map<tblUser, User>(e.User);
                        }
                        rows.Add(recipe);
                    }
                }
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
