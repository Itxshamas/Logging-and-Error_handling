using logDemoApplication.Data;
using logDemoApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace logDemoApplication.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            _logger.LogInformation("Fetching all products from DB");
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                _logger.LogWarning("Product id {Id} not found", id);
                throw new KeyNotFoundException($"Product id {id} not found");
            }

            _logger.LogInformation("Product id {Id} found", id);
            return product;
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            _logger.LogInformation("Product added: {@Product}", product);
        }
    }
}
