namespace CZ.CalZone.PL.Entities
{
    public partial class tblEntry : IEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid FoodId { get; set; }
        public int Quantity { get; set; }
        public string Meal { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public virtual tblCustomer Customer { get; set; } = null!;
        public virtual tblFood Food { get; set; } = null!;
    }
}
