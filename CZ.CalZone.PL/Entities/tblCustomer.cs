namespace CZ.CalZone.PL.Entities
{
    public class tblCustomer
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Weight { get; set; }
        public int Height { get; set; }
        public DateTime Birthdate { get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int ActivityLevel { get; set; }
        public Guid UserId { get; set; }

        public virtual tblUser User { get; set; } = null!;
        public virtual ICollection<tblEntry> Entries { get; set; } = new List<tblEntry>();
    }
}
