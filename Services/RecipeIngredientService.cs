using CaloriesApp.Data;
using CaloriesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CaloriesApp.Services
{
    public class RecipeIngredientService
    {
        private readonly AppDbContext _context;

        public RecipeIngredientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RecipeIngredient>> GetAllRecipeIngredientsAsync()
        {
            return await _context.RecipeIngredients
                .Include(ri => ri.Recipe)
                .Include(ri => ri.Ingredient)
                    .ThenInclude(i => i!.Unit)
                .ToListAsync();
        }

        public async Task<List<RecipeIngredient>> GetRecipeIngredientsByRecipeIdAsync(int recipeId)
        {
            return await _context.RecipeIngredients
                .Where(ri => ri.RecipeId == recipeId)
                .Include(ri => ri.Ingredient)
                    .ThenInclude(i => i!.Unit)
                .ToListAsync();
        }

        public async Task AddRecipeIngredientAsync(RecipeIngredient recipeIngredient)
        {
            _context.RecipeIngredients.Add(recipeIngredient);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRecipeIngredientAsync(RecipeIngredient recipeIngredient)
        {
            var existing = await _context.RecipeIngredients.FindAsync(recipeIngredient.Id);
            if (existing != null)
            {
                existing.RecipeId = recipeIngredient.RecipeId;
                existing.IngredientId = recipeIngredient.IngredientId;
                existing.Quantity = recipeIngredient.Quantity;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRecipeIngredientAsync(int id)
        {
            var item = await _context.RecipeIngredients.FindAsync(id);
            if (item != null)
            {
                _context.RecipeIngredients.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
