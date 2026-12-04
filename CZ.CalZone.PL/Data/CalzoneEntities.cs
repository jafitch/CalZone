using CZ.CalZone.PL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CZ.CalZone.PL.Data
{
    public class CalZoneEntities : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        Guid[] userId = new Guid[5];
        Guid[] customerId = new Guid[5];
        Guid[] foodId = new Guid[5];
        Guid[] entryId = new Guid[8];
        Guid[] recipeId = new Guid[5];

        public virtual DbSet<tblUser> tblUsers { get; set; }
        public virtual DbSet<tblCustomer> tblCustomers { get; set; }
        public virtual DbSet<tblFood> tblFoods { get; set; }
        public virtual DbSet<tblEntry> tblEntries { get; set; }
        public virtual DbSet<tblRecipe> tblRecipes { get; set; }

        public CalZoneEntities(DbContextOptions<CalZoneEntities> options) : base(options)
        {

        }

        public CalZoneEntities()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            CreateUsers(modelBuilder);
            CreateCustomers(modelBuilder);
            CreateFoods(modelBuilder);
            CreateEntries(modelBuilder);
            createRecipes(modelBuilder);
        }

        private void CreateUsers(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < userId.Length; i++)
            {
                userId[i] = Guid.NewGuid();
            }

            modelBuilder.Entity<tblUser>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblUser_Id");

                entity.ToTable("tblUser");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);
                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<tblUser>().HasData(
                new tblUser { Id = userId[0], Username = "admin", Password = GetHash("admin") },
                new tblUser { Id = userId[1], Username = "smarin", Password = GetHash("maple") },
                new tblUser { Id = userId[2], Username = "JordanJF", Password = GetHash("JordanJF") },
                new tblUser { Id = userId[3], Username = "bfoote", Password = GetHash("maple") },
                new tblUser { Id = userId[4], Username = "Other", Password = GetHash("Other") }
                
            );
        }

        private void CreateCustomers(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < customerId.Length; i++)
                customerId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblCustomer>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblCustomer_Id");

                entity.ToTable("tblCustomer");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);
                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);
                entity.Property(e => e.Weight).IsRequired();
                entity.Property(e => e.Height).IsRequired();
                entity.Property(e => e.Gender)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Birthdate).IsRequired();
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false);
                entity.Property(e => e.ActivityLevel).IsRequired();
                entity.Property(e => e.WeightGoal).IsRequired();

                entity.HasOne(e => e.User)
                    .WithMany(e => e.Customers)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblCustomer_tblUser_UserId");
                
            });

            modelBuilder.Entity<tblCustomer>().HasData(new tblCustomer
            {
                Id = customerId[0],
                FirstName = "admin",
                LastName = "admin",
                Weight = 180,
                Height = 70,
                Gender="Female",
                Birthdate = new DateTime(1990, 1, 1),
                Email = "admin@admin.com",
                Phone = "9209999999",
                ActivityLevel = 2,
                WeightGoal = 0,
                UserId = userId[0]
            });

            modelBuilder.Entity<tblCustomer>().HasData(new tblCustomer
            {
                Id = customerId[1],
                FirstName = "Steve",
                LastName = "Marin",
                Weight = 213,
                Height = 75,
                Gender = "Male",
                Birthdate = new DateTime(1995, 3, 15),
                Email = "steve.marin@example.com",
                Phone = "9205879797",
                ActivityLevel = 2,
                WeightGoal = 1,
                UserId = userId[1]
            });

            modelBuilder.Entity<tblCustomer>().HasData(new tblCustomer
            {
                Id = customerId[2],
                FirstName = "Jordan",
                LastName = "Fredericks",
                Weight = 224,
                Height = 69,
                Gender = "Male",
                Birthdate = new DateTime(2000, 7, 21),
                Email = "jordan.fredericks@example.com",
                Phone = "9201234567",
                ActivityLevel = 2,
                WeightGoal = 1,
                UserId = userId[2]
            });

            modelBuilder.Entity<tblCustomer>().HasData(new tblCustomer
            {
                Id = customerId[3],
                FirstName = "Other",
                LastName = "Other",
                Weight = 180,
                Height = 70,
                Gender = "Female",
                Birthdate = new DateTime(1990, 1, 1),
                Email = "other.other@example.com",
                Phone = "9209876543",
                ActivityLevel = 2,
                WeightGoal = 0,
                UserId = userId[3]
            });

            
        }

        private void CreateFoods(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < foodId.Length; i++)
                foodId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblFood>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblFood_Id");

                entity.ToTable("tblFood");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.ProductBrand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Calories).IsRequired();
                entity.Property(e => e.Protein).IsRequired();
                entity.Property(e => e.Carbs).IsRequired();
                entity.Property(e => e.Fats).IsRequired();
            });

            modelBuilder.Entity<tblFood>().HasData(
                new tblFood
                {
                    Id = foodId[0],
                    ProductBrand = "Eggo",
                    Description = "Frozen Waffles",
                    Calories = 280,
                    Protein = 8,
                    Carbs = 41,
                    Fats = 9
                },
                new tblFood
                {
                    Id = foodId[1],
                    ProductBrand = "Chobani",
                    Description = "Greek Yogurt",
                    Calories = 140,
                    Protein = 20,
                    Carbs = 8,
                    Fats = 3
                },
                new tblFood
                {
                    Id = foodId[2],
                    ProductBrand = "General Mills",
                    Description = "Honey Nut Cheerios",
                    Calories = 110,
                    Protein = 2,
                    Carbs = 23,
                    Fats = 2
                },
                new tblFood
                {
                    Id = foodId[3],
                    ProductBrand = "Oscar Mayer",
                    Description = "Beef Hot Dogs",
                    Calories = 280,
                    Protein = 12,
                    Carbs = 2,
                    Fats = 25
                },
                new tblFood
                {
                    Id = foodId[4],
                    ProductBrand = "Other",
                    Description = "Other Food",
                    Calories = 100,
                    Protein = 5,
                    Carbs = 15,
                    Fats = 5
                }
            );
        }

        private void CreateEntries(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < entryId.Length; i++)
                entryId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblEntry>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblEntry_Id");

                entity.ToTable("tblEntry");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.Meal)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Date).IsRequired();

                entity.HasOne(e => e.Customer)
                    .WithMany(e => e.Entries)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblEntry_tblCustomer_CustomerId");

                entity.HasOne(e => e.Food)
                    .WithMany(e => e.Entries)
                    .HasForeignKey(e => e.FoodId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblEntry_tblFood_FoodId");
            });

            modelBuilder.Entity<tblEntry>().HasData(
                new tblEntry
                {
                    Id = entryId[0],
                    CustomerId = customerId[0],
                    FoodId = foodId[0],
                    Quantity = 2,
                    Meal = "Breakfast",
                    Date = new DateTime(2026, 9, 13)
                },
                new tblEntry
                {
                    Id = entryId[1],
                    CustomerId = customerId[0],
                    FoodId = foodId[1],
                    Quantity = 1,
                    Meal = "Snack",
                    Date = new DateTime(2026, 9, 13)
                },
                new tblEntry
                {
                    Id = entryId[2],
                    CustomerId = customerId[1],
                    FoodId = foodId[2],
                    Quantity = 3,
                    Meal = "Breakfast",
                    Date = new DateTime(2026, 9, 12)
                },
                new tblEntry
                {
                    Id = entryId[3],
                    CustomerId = customerId[1],
                    FoodId = foodId[3],
                    Quantity = 1,
                    Meal = "Lunch",
                    Date = new DateTime(2026, 9, 12)
                },
                new tblEntry
                {
                    Id = entryId[4],
                    CustomerId = customerId[2],
                    FoodId = foodId[0],
                    Quantity = 1,
                    Meal = "Breakfast",
                    Date = new DateTime(2026, 9, 11)
                },
                new tblEntry
                {
                    Id = entryId[5],
                    CustomerId = customerId[2],
                    FoodId = foodId[1],
                    Quantity = 2,
                    Meal = "Lunch",
                    Date = new DateTime(2026, 9, 11)
                },
                new tblEntry
                {
                    Id = entryId[6],
                    CustomerId = customerId[0],
                    FoodId = foodId[2],
                    Quantity = 1,
                    Meal = "Dinner",
                    Date = new DateTime(2026, 9, 10)
                },
                new tblEntry
                {
                    Id = entryId[7],
                    CustomerId = customerId[1],
                    FoodId = foodId[3],
                    Quantity = 2,
                    Meal = "Other",
                    Date = new DateTime(2026, 9, 10)
                }
            );
        }
        private void createRecipes(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < recipeId.Length; i++)
                recipeId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblRecipe>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblRecipe_Id");
                entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.Url).IsRequired().HasMaxLength(255);
                entity.HasOne(e => e.User)
                    .WithMany(e => e.Recipes)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblRecipe_tblUser_UserId");
            });
            modelBuilder.Entity<tblRecipe>().HasData(
                new tblRecipe
                {
                    Id = recipeId[0],
                    Title = "Spaghetti",
                    Description = "A classic Italian pasta dish with rich meat sauce.",
                    Category=3,
                    Url = "https://www.inspiredtaste.net/38940/spaghetti-with-meat-sauce-recipe/",
                    UserId = userId[0]
                },
                new tblRecipe
                {
                    Id = recipeId[1],
                    Title = "Low Calorie Dinners",
                    Description = "21 dinner ideas for 500 calories or less.",
                    Category = 3,
                    Url = "https://www.eatingwell.com/gallery/7826527/500-calorie-beef-dinner-recipes/",
                    UserId = userId[1]
                },
                new tblRecipe
                {
                    Id = recipeId[2],
                    Title = "Skinny Sesame Chicken",
                    Category = 3,
                    Description = "All the flavor of a classic sesame chicken without the guilt.",
                    Url = "https://cookingmadehealthy.com/skinny-sesame-chicken/",
                    UserId = userId[2]
                },
                new tblRecipe
                {
                    Id = recipeId[3],
                    Title = "Low Cal Cheesecake",
                    Category=6,
                    Description = "A rich cheesecake for that late night craving",
                    Url = "https://thebigmansworld.com/healthy-cheesecake/",
                    UserId = userId[3]
                },
                new tblRecipe
                {
                    Id = recipeId[4],
                    Title = "Other",
                    Category=9,
                    Description = "Other Recipe Description",
                    Url = "https://www.example.com/other-recipe",
                    UserId = userId[4]
                }
            );
        }
        private static string GetHash(string Password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(Password);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
