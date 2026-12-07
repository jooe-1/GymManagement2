namespace GymManagement2.Data.Seed
{
    public static class DataBaseSeeder
    {
        public static async Task SeedAsync(AppDbContext dbContext)
        {
            await PlanSeeder.SeedAsync(dbContext);
        }
    }
}
