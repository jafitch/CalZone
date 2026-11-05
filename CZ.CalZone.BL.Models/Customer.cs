using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CZ.CalZone.BL.Models
{
    public class Customer
    {
        public Guid Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set;} = null!;
        [DisplayName("Last Name")]
        public string LastName { get; set; } = null!;
        [DisplayName("Weight (lbs)")]
        public int Weight { get; set; }
        [DisplayName("Height (inches)")]
        public int Height { get; set; }
        public string Gender { get; set; } = string.Empty;
        [DisplayName("Birth Date")]
        public DateTime Birthdate { get; set; }
        public string Email { get; set; } = null!;
        [DisplayName("Phone Number")]
        public string Phone { get; set; } = null!;

        public int ActivityLevel { get; set; }
        public int WeightGoal { get; set; }
        public Guid UserId { get; set; }
        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - Birthdate.Year;
            if (Birthdate.Date > today.AddYears(-age)) age--;
            return age;
        }
        public double BMR
        {
            get
            {                 // Calculate BMR using the Mifflin-St Jeor Equation
                string genderLower = Gender?.ToLower()?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(genderLower))
                {
                    // Return 0 or a default value instead of throwing
                    return 0;
                }

                // Convert imperial units to metric (Mifflin-St Jeor requires kg and cm)
                double weightKg = Weight / 2.20462;
                double heightCm = Height * 2.54;

                if (genderLower == "male")
                {
                    return (10 * weightKg + 6.25 * heightCm - 5 * GetAge() + 5);
                }
                else if (genderLower == "female")
                {
                    return (10 * weightKg + 6.25 * heightCm - 5 * GetAge() - 161);
                }
                else
                {
                    throw new InvalidOperationException("Gender must be 'male' or 'female' to calculate BMR.");
                }
            }
        }
        public double TDEE
        {
            get
            {
                // Calculate TDEE based on BMR and activity level
                double activityMultiplier = ActivityLevel switch
                {
                    1 => 1.2,    // Sedentary
                    2 => 1.375,  // Lightly active
                    3 => 1.55,   // Moderately active
                    4 => 1.725,  // Very active
                    5 => 1.9,    // Extra active
                    _ => 0
                };
                return (BMR * activityMultiplier);
            }
        }
        public double DailyCaloricIntake
        {
            get
            {
                // Calculate daily caloric intake based on TDEE and weight goal
                // For simplicity, let's assume a weight loss goal of 500 calories deficit per day
                double caloricAdjustment = WeightGoal switch
                {
                    1 => -500, // Weight loss
                    2 => 500,  // Weight gain
                    0=> 0       // Maintenance
                };
                return TDEE + caloricAdjustment;
            }
        }
        
    }
    public class CalorieProgress
    {
        
        public double GoalCalories { get; set; }
        public double CurrentCalories { get; set; }
        public double GoalProtein { get; set; }
        public double CurrentProtein { get; set; }
        public double GoalCarbs { get; set; }
        public double CurrentCarbs { get; set; }
        public double GoalFats { get; set; }
        public double CurrentFats { get; set; }
    }
}
