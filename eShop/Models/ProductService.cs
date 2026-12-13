using Microsoft.EntityFrameworkCore;

namespace eShop.Models
{
    public class ProductService
    {
        private readonly AppDbContext context;
        public ProductService(AppDbContext context)
        {
            this.context = context;
        }

        public List<Product> GetAllProducts()
        {
            return context.Products.AsNoTracking().ToList();
        }

        public Product? GetById(int id)
        {
            return context.Products.FirstOrDefault(x => x.Id == id);
        }

        public void AddProduct(Product product)
        {
            context.Products.Add(product);
            context.SaveChanges();
        }
        public void UpdateProduct(Product product)
        {
            var existing = context.Products.Find(product.Id);
            if (existing is not null)
            {
                context.Entry(existing).CurrentValues.SetValues(product);
                context.SaveChanges();
            }
        }
        public void DeleteProduct(int id)
        {
            var product = context.Products.FirstOrDefault(p => p.Id == id);
            if(product is not null)
            {
                context.Products.Remove(product);
                context.SaveChanges();
            }
        }
    }
}
