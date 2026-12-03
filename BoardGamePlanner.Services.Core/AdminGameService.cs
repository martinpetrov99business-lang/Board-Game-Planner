using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Admin;
using BoardGamePlanner.ViewModels.Games;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class AdminGameService : IAdminGameService
    {
        private readonly ApplicationDbContext dbContext;

        public AdminGameService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<AdminGameViewModel>> GetAllAsync()
        {
            return await dbContext.Games
                .AsNoTracking()
                .OrderBy(g => g.Title)
                .Select(g => new AdminGameViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    CreatorName = g.Creator != null
                        ? g.Creator.UserName
                        : null,
                    MinPlayers = g.MinPlayers,
                    MaxPlayers = g.MaxPlayers,
                    Complexity = g.Complexity,
                    UsedInNightsCount = g.GameNightGames.Count()
                })
                .ToListAsync();
        }

        public async Task<GameFormViewModel?> GetFormAsync(int id)
        {
            return await dbContext.Games
                .AsNoTracking()
                .Where(g => g.Id == id)
                .Select(g => new GameFormViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    Description = g.Description,
                    MinPlayers = g.MinPlayers,
                    MaxPlayers = g.MaxPlayers,
                    PlayTimeMinutes = g.PlayTimeMinutes,
                    Complexity = g.Complexity,
                    ImageUrl = g.ImageUrl
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(GameFormViewModel model)
        {
            Game? game = await dbContext.Games.FindAsync(model.Id);

            if (game == null)
            {
                return false;
            }

            game.Title = model.Title;
            game.Description = model.Description;
            game.MinPlayers = model.MinPlayers;
            game.MaxPlayers = model.MaxPlayers;
            game.PlayTimeMinutes = model.PlayTimeMinutes;
            game.Complexity = model.Complexity;
            game.ImageUrl = model.ImageUrl;

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsInUseAsync(int id)
        {
            return await dbContext.GameNightGames
                .AnyAsync(g => g.GameId == id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Game? game = await dbContext.Games.FindAsync(id);

            if (game == null)
            {
                return false;
            }

            if (await IsInUseAsync(id))
            {
                return false;
            }

            dbContext.Games.Remove(game);
            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}