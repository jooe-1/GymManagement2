using GymManagement2.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement2.Data.Seed
{
    public static class PlanSeeder
    {
        public static async Task SeedAsync(AppDbContext dbContext)
        {
            if (await dbContext.Plans.AnyAsync())
            {
                return;
            }

            var createdAt = DateTime.UtcNow;
            var plans = new List<Plan>
            {
                new()
                {
                    Name = "Monthly",
                    Description = "Full gym access for one month.",
                    DurationDays = 30,
                    Price = 29.99m,
                    IsActive = true,
                    CreatedAt = createdAt
                },
                new()
                {
                    Name = "Quarterly",
                    Description = "Full gym access for three months.",
                    DurationDays = 90,
                    Price = 79.99m,
                    IsActive = true,
                    CreatedAt = createdAt
                },
                new()
                {
                    Name = "Annual",
                    Description = "Full gym access for one year.",
                    DurationDays = 365,
                    Price = 249.99m,
                    IsActive = true,
                    CreatedAt = createdAt
                }
            };

            await dbContext.Plans.AddRangeAsync(plans);
            await dbContext.SaveChangesAsync();

        }
    }
}
