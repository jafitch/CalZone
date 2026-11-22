namespace CZ.CalZone.PL.Entities
{
    public partial class tblUser : IEntity
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public virtual ICollection<tblCustomer> Customers { get; set; } = new List<tblCustomer>();
        public virtual ICollection<tblRecipe> Recipes { get; set; } = new List<tblRecipe>();
    }
}
