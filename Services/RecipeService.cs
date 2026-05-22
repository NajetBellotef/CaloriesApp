using CaloriesApp.Data;
using CaloriesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CaloriesApp.Services
{
    public class RecipeService
    {
        private readonly AppDbContext _context;

        public RecipeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            return await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.CuisineType)
                .ToListAsync();
        }

        public async Task AddRecipeAsync(Recipe recipe)
        {
            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRecipeAsync(Recipe recipe)
        {
            var existing = await _context.Recipes.FindAsync(recipe.Id);
            if (existing != null)
            {
                existing.Name = recipe.Name;
                existing.Description = recipe.Description;
                existing.Servings = recipe.Servings;
                existing.CategoryId = recipe.CategoryId;
                existing.CuisineTypeId = recipe.CuisineTypeId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRecipeAsync(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<double> GetTotalCaloriesAsync(int recipeId)
        {
            var recipe = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == recipeId);

            if (recipe == null) return 0;
            return recipe.RecipeIngredients.Sum(ri => ri.Quantity * ri.Ingredient!.CaloriesPerUnit);
        }

        public async Task<double> GetCaloriesPerPersonAsync(int recipeId)
        {
            var recipe = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == recipeId);

            if (recipe == null || recipe.Servings <= 0) return 0;
            var total = recipe.RecipeIngredients.Sum(ri => ri.Quantity * ri.Ingredient!.CaloriesPerUnit);
            return total / recipe.Servings;
        }

        public async Task<Dictionary<string, int>> GetRecipesCountByCategoryAsync()
        {
            return await _context.Recipes
                .Include(r => r.Category)
                .GroupBy(r => r.Category!.Name)
                .Select(g => new { CategoryName = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryName, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetRecipesCountByCuisineTypeAsync()
        {
            return await _context.Recipes
                .Include(r => r.CuisineType)
                .GroupBy(r => r.CuisineType!.Name)
                .Select(g => new { CuisineTypeName = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CuisineTypeName, x => x.Count);
        }

        public async Task<int> GetTotalRecipesCountAsync()
        {
            return await _context.Recipes.CountAsync();
        }

        public async Task<string> GetTopCategoryAsync()
        {
            var result = await _context.Recipes
                .Include(r => r.Category)
                .GroupBy(r => r.Category!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefaultAsync();

            return result?.Name ?? "N/A";
        }

        public async Task<string> GetTopCuisineTypeAsync()
        {
            var result = await _context.Recipes
                .Include(r => r.CuisineType)
                .GroupBy(r => r.CuisineType!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefaultAsync();

            return result?.Name ?? "N/A";
        }
    }
}
