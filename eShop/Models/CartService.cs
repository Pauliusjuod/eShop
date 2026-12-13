using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace eShop.Models
{
    public class CartService
    {
        private readonly AppDbContext context;
        private readonly AuthenticationStateProvider authProvider;

        private List<Product> items = new List<Product>();
        private string? userId;
        private Task? initTask;

        public event Action? OnChange;

        public CartService(AppDbContext context, AuthenticationStateProvider authProvider)
        {
            this.context = context;
            this.authProvider = authProvider;
        }

        public Task InitAsync()
        {
            initTask ??= LoadAsync();
            return initTask;
        }

        private async Task LoadAsync()
        {
            var state = await authProvider.GetAuthenticationStateAsync();
            var user = state.User;

            if (user.Identity?.IsAuthenticated != true)
            {
                return;
            }

            userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return;
            }

            var productIds = context.CartItems
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Id)
                .Select(c => c.ProductId)
                .ToList();

            var products = context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .ToList();

            items = new List<Product>();
            foreach (var id in productIds)
            {
                var product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    items.Add(product);
                }
            }
        }

        public List<Product> GetItems()
        {
            return new List<Product>(items);
        }

        public void Add(Product product)
        {
            items.Add(product);

            if (userId != null)
            {
                context.CartItems.Add(new CartItem { UserId = userId, ProductId = product.Id });
                context.SaveChanges();
            }

            OnChange?.Invoke();
        }

        public void Remove(Product product)
        {
            var existing = items.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                items.Remove(existing);
            }

            if (userId != null)
            {
                var row = context.CartItems
                    .FirstOrDefault(c => c.UserId == userId && c.ProductId == product.Id);
                if (row != null)
                {
                    context.CartItems.Remove(row);
                    context.SaveChanges();
                }
            }

            OnChange?.Invoke();
        }

        public void Clear()
        {
            items.Clear();

            if (userId != null)
            {
                var rows = context.CartItems.Where(c => c.UserId == userId).ToList();
                context.CartItems.RemoveRange(rows);
                context.SaveChanges();
            }

            OnChange?.Invoke();
        }

        public decimal GetTotal()
        {
            return items.Sum(p => p.Price);
        }

        public int Count()
        {
            return items.Count;
        }
    }
}