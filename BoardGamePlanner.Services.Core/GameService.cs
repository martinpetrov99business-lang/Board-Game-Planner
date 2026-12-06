using BoardGamePlanner.Common;
using BoardGamePlanner.Data;
using BoardGamePlanner.Data.Models;
using BoardGamePlanner.Services.Core.Contracts;
using BoardGamePlanner.ViewModels.Games;
using BoardGamePlanner.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlanner.Services.Core
{
    public class GameService : IGameService
    {
        private readonly ApplicationDbContext dbContext;

        public GameService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<PagedResult<GameIndexViewModel>> GetAllAsync(
     GameQueryModel query, string? userId)
        {
            IQueryable<Game> games = dbContext.Games
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                string search = query.Search.Trim();

                games = games.Where(g => g.Title.Contains(search));
            }

            if (query.Complexity.HasValue)
            {
                games = games.Where(g => g.Complexity == query.Complexity.Value);
            }

            if (query.Players.HasValue)
            {
                int players = query.Players.Value;

                games = games.Where(g => g.MinPlayers <= players &&
                                         g.MaxPlayers >= players);
            }

            int totalCount = await games.CountAsync();

            int pageSize = PagingConstants.PageSize;

            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            int page = Math.Clamp(query.Page, 1, Math.Max(1, totalPages));

            List<GameIndexViewModel> items = await games
                .OrderBy(g => g.Title)
                .ThenBy(g => g.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GameIndexViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    MinPlayers = g.MinPlayers,
                    MaxPlayers = g.MaxPlayers,
                    PlayTimeMinutes = g.PlayTimeMinutes,
                    Complexity = g.Complexity,
                    IsCreator = userId != null && g.CreatorId == userId
                })
                .ToListAsync();

            return new PagedResult<GameIndexViewModel>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<GameDetailsViewModel?> GetDetailsAsync(int id, string? userId)
        {
            return await dbContext.Games
                .AsNoTracking()
                .Where(g => g.Id == id)
                .Select(g => new GameDetailsViewModel
                {
                    Id = g.Id,
                    Title = g.Title,
                    MinPlayers = g.MinPlayers,
                    MaxPlayers = g.MaxPlayers,
                    PlayTimeMinutes = g.PlayTimeMinutes,
                    Complexity = g.Complexity,
                    Description = g.Description,
                    ImageUrl = g.ImageUrl,
                    IsCreator = userId != null && g.CreatorId == userId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<GameFormViewModel?> GetFormAsync(int id)
        {
            Game? game = await dbContext.Games
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null)
            {
                return null;
            }

            return new GameFormViewModel
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                MinPlayers = game.MinPlayers,
                MaxPlayers = game.MaxPlayers,
                PlayTimeMinutes = game.PlayTimeMinutes,
                Complexity = game.Complexity,
                ImageUrl = game.ImageUrl
            };
        }

        public async Task<int> CreateAsync(GameFormViewModel model, string userId)
        {
            Game game = new Game
            {
                Title = model.Title,
                Description = model.Description,
                MinPlayers = model.MinPlayers,
                MaxPlayers = model.MaxPlayers,
                PlayTimeMinutes = model.PlayTimeMinutes,
                Complexity = model.Complexity,
                ImageUrl = model.ImageUrl,
                CreatorId = userId
            };

            await dbContext.Games.AddAsync(game);
            await dbContext.SaveChangesAsync();

            return game.Id;
        }

        public async Task<bool> UpdateAsync(GameFormViewModel model)
        {
            Game? game = await dbContext.Games
                .FindAsync(model.Id);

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

        public async Task<bool> DeleteAsync(int id)
        {
            Game? game = await dbContext.Games.FindAsync(id);

            if (game == null)
            {
                return false;
            }

            dbContext.Games.Remove(game);
            await dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> IsCreatorAsync(int gameId, string userId)
        {
            return await dbContext.Games
                .AnyAsync(g => g.Id == gameId && g.CreatorId == userId);
        }

        public async Task<bool> IsInUseAsync(int gameId)
        {
            return await dbContext.GameNightGames
                .AnyAsync(x => x.GameId == gameId);
        }

        public async Task<bool> TitleExistsAsync(string title, int id)
        {
            return await dbContext.Games
                .AnyAsync(g => g.Title == title && g.Id != id);
        }
    }
}
