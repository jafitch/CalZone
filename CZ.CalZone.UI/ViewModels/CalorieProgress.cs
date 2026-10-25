namespace CZ.CalZone.UI.ViewModels
{
    public class CalorieProgress
    {
        public int CurrentCalories { get; set; }
        public int GoalCalories { get; set; }
        public double ProgressPercentage => GoalCalories == 0 ? 0 : Math.Min((double)CurrentCalories / GoalCalories * 100, 100);
        public double CurrentProtein { get; set; }
        public double GoalProtein { get; set; }
        public double ProteinProgressPercentage => GoalProtein == 0 ? 0 : Math.Min(CurrentProtein / GoalProtein * 100, 100);
        public double CurrentCarbs { get; set; }
        public double GoalCarbs { get; set; }
        public double CarbsProgressPercentage => GoalCarbs == 0 ? 0 : Math.Min(CurrentCarbs / GoalCarbs * 100, 100);
        public double CurrentFats { get; set; }
        public double GoalFats { get; set; }
        public double FatsProgressPercentage => GoalFats == 0 ? 0 : Math.Min(CurrentFats / GoalFats * 100, 100);

    }
}
