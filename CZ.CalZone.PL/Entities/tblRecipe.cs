using System.Runtime.InteropServices.Marshalling;

namespace CZ.CalZone.PL.Entities
{
    public partial class tblRecipe : IEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Category { get; set; }
        public string Url { get; set; } = string.Empty;
        public virtual tblUser User { get; set; } = null!;
    }
}
