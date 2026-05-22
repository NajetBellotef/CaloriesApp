using CaloriesApp.Data;
using CaloriesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CaloriesApp.Services
{
    public class CuisineTypeService
    {
        private readonly AppDbContext _context;

        public CuisineTypeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CuisineType>> GetAllCuisineTypesAsync()
        {
            return await _context.CuisineTypes.ToListAsync();
        }

        public async Task AddCuisineTypeAsync(CuisineType cuisineType)
        {
            _context.CuisineTypes.Add(cuisineType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCuisineTypeAsync(CuisineType cuisineType)
        {
            var existing = await _context.CuisineTypes.FindAsync(cuisineType.Id);
            if (existing != null)
            {
                existing.Name = cuisineType.Name;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteCuisineTypeAsync(int id)
        {
            var cuisineType = await _context.CuisineTypes.FindAsync(id);
            if (cuisineType != null)
            {
                _context.CuisineTypes.Remove(cuisineType);
                await _context.SaveChangesAsync();
            }
        }
    }
}
