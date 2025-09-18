using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO
{
    public class ProductDAO : SingletonBase<ProductDAO>
    {
        private readonly CosmeticsDbContext _context;

        public ProductDAO()
        {
            _context = new CosmeticsDbContext();
        }

        public async Task<List<CosmeticInformation>> GetAllAsync()
        {
            var products = await _context.CosmeticInformations.Include(p => p.Category).ToListAsync();
            return products;
        }

        public async Task<CosmeticInformation?> GetByIdAsync(string id)
        {
            var product = await _context.CosmeticInformations
                               .Include(p => p.Category)
                               .FirstOrDefaultAsync(p => p.CosmeticId == id);
            return product;
        }

        public async Task<CosmeticInformation> CreateAsync(CosmeticInformation cosmeticInformation)
        {
            await _context.CosmeticInformations.AddAsync(cosmeticInformation);
            await _context.SaveChangesAsync();
            return cosmeticInformation;
        }

        public async Task<CosmeticInformation?> UpdateAsync(CosmeticInformation cosmeticInformation, string id)
        {
            var existingProduct = await _context.CosmeticInformations.FirstOrDefaultAsync(p => p.CosmeticId == id);
            if (existingProduct == null)
            {
                return null;
            }
            existingProduct.CosmeticName = cosmeticInformation.CosmeticName;
            existingProduct.SkinType = cosmeticInformation.SkinType;
            existingProduct.ExpirationDate = cosmeticInformation.ExpirationDate;
            existingProduct.CosmeticSize = cosmeticInformation.CosmeticSize;
            existingProduct.DollarPrice = cosmeticInformation.DollarPrice;
            existingProduct.CategoryId = cosmeticInformation.CategoryId;

            await _context.SaveChangesAsync();
            return existingProduct;
        }

        public async Task<CosmeticInformation?> DeleteAsync(string id)
        {
            var existingProduct = await _context.CosmeticInformations.FirstOrDefaultAsync(p => p.CosmeticId == id);
            if (existingProduct == null)
            {
                return null;
            }
            _context.CosmeticInformations.Remove(existingProduct);
            await _context.SaveChangesAsync();
            return existingProduct;
        }
    }
}