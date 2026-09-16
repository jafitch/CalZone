namespace CZ.CalZone.PL.Entities
{
    public partial class tblFood : IEntity
    {
        public Guid Id { get; set; }
        public string ProductBrand { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fats { get; set; }
        public virtual ICollection<tblEntry> Entries { get; set; } = new List<tblEntry>();
    }
}
