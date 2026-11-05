using System.Linq.Expressions;

namespace CZ.CalZone.BL
{
    public class EntryManager : GenericManager<tblEntry>
    {
        public EntryManager(DbContextOptions<CalZoneEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Entry entry, bool rollback = false)
        {
            try
            {
                tblEntry row = Map<Entry, tblEntry>(entry);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Entry entry, bool rollback = false)
        {
            try
            {
                tblEntry row = Map<Entry, tblEntry>(entry);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Entry>> LoadAsync()
        {
            try
            {
                List<Entry> rows = new List<Entry>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblEntry, Entry>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public new async Task<Entry?> LoadByIdAsync(Guid id)
        {
            try
            {
                tblEntry? row = await base.LoadByIdAsync(id);
                if (row == null)
                    return null;

                return Map<tblEntry, Entry>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<Entry>> GetDailyEntriesWithFoodAsync(Guid customerId, DateTime date)
        {
            // Uses your GenericManager LoadAsync to filter in SQL and JOIN the Food table
            var tblEntries = await base.LoadAsync(
                filter: e => e.CustomerId == customerId && e.Date.Date == date.Date,
                includeProperties: new Expression<Func<tblEntry, object>>[] { e => e.Food }
            );

            List<Entry> entries = new List<Entry>();
            foreach (var row in tblEntries)
            {
                // Map the entry
                var entry = Map<tblEntry, Entry>(row);

                // Map the included Food data
                if (row.Food != null)
                {
                    entry.Food = Map<tblFood, Food>(row.Food);
                }

                entries.Add(entry);
            }

            return entries;
        }
    }
}
