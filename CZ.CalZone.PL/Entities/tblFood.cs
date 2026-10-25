namespace CZ.CalZone.PL.Entities
{
    public partial class tblFood : IEntity
    {
        public Guid Id { get; set; }
        public string ProductBrand { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fats { get; set; }
        public virtual ICollection<tblEntry> Entries { get; set; } = new List<tblEntry>();
    }
}
