namespace CZ.CalZone.PL.Entities
{
    public partial class tblCustomer : IEntity
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Weight { get; set; }
        public int Height { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateTime Birthdate { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int ActivityLevel { get; set; }
        public int WeightGoal { get; set; }
        public Guid UserId { get; set; }
        public virtual tblUser User { get; set; } = null!;
        public virtual ICollection<tblEntry> Entries { get; set; } = new List<tblEntry>();
    }
}
