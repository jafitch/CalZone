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
    }
}
