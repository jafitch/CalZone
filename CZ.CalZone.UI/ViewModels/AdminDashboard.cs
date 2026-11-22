namespace CZ.CalZone.UI.ViewModels
{
    public class AdminDashboard
    {
        public int UserCount { get; set; }
        public int CustomerCount { get; set; }
        public int FoodCount { get; set; }
        public int EntryCount { get; set; }
        public int EntriesToday { get; set; }
        public int CustomersActiveToday { get; set; }
        public double CaloriesToday { get; set; }
        public string? Error { get; set; }
        public List<AdminRecentEntry> RecentEntries { get; set; } = new();
        public List<AdminCustomerRow> Customers { get; set; } = new();
    }

    public class AdminRecentEntry
    {
        public string CustomerName { get; set; } = "";
        public string FoodName { get; set; } = "";
        public string Meal { get; set; } = "";
        public DateTime Date { get; set; }
        public int Quantity { get; set; }
        public double Calories { get; set; }
    }

    public class AdminCustomerRow
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public double? DailyGoal { get; set; }
        public int EntriesToday { get; set; }
    }
}
