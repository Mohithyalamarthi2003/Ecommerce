using Ecommerce.Data;
using Ecommerce.Dtos;
using Ecommerce.Services.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Caching.Memory;

namespace Ecommerce.Services.Implementation
{
    public class ProductEdit : IProductEdit
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public ProductEdit(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<ProductUpdateDto>EditProduct(int id, ProductUpdateDto dto)
        {
            
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return null;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.AvailableQuantity = dto.AvailableQuantity;

            await _context.SaveChangesAsync();

            return new ProductUpdateDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                AvailableQuantity = product.AvailableQuantity
            };
        }
    }
}