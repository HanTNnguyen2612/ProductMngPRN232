using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO
{
    public class CategoryDAO : SingletonBase<CategoryDAO>
    {
        private readonly CosmeticsDbContext _context;

        public CategoryDAO()
        {
            _context = new CosmeticsDbContext();
        }

        public async Task<List<CosmeticCategory>> GetAllAsync()
        {
            var categories = await _context.CosmeticCategories.Include(c => c.CosmeticInformations).ToListAsync();
            return categories;
        }
    }
}