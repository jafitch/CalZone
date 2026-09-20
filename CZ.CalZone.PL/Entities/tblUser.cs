namespace CZ.CalZone.PL.Entities
{
    public class tblUser
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public virtual ICollection<tblCustomer> Customers { get; set; } = new List<tblCustomer>();
    }
}
