namespace CZ.CalZone.PL.Entities
{
    public class tblFood
    {
        public Guid Id { get; set; }
        public string ProductBrand { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fats { get; set; }

        public virtual ICollection<tblEntry> Entries { get; set; } = new List<tblEntry>();
    }
}
