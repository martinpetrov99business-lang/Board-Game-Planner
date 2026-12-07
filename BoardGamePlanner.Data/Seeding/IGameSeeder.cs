namespace BoardGamePlanner.Data.Seeding
{
    public interface IGameSeeder
    {
        Task SeedGameCreatorsAsync();
    }
}