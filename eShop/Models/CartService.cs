using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace eShop.Models
{
    public class CartLine
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal LineTotal => Product.Price * Quantity;
    }

    public class CartService
    {
        private const int MaxQuantity = 99;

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

        // Prekes sugrupuotos pagal pavadinima su kiekiu (krepselio puslapiui)
        public List<CartLine> GetLines()
        {
            return items
                .GroupBy(p => p.Id)
                .Select(g => new CartLine { Product = g.First(), Quantity = g.Count() })
                .ToList();
        }

        public int GetQuantity(Product product)
        {
            return items.Count(p => p.Id == product.Id);
        }

        public void Add(Product product, int quantity = 1)
        {
            var room = MaxQuantity - GetQuantity(product);
            quantity = Math.Min(quantity, room);
            if (quantity <= 0)
            {
                return;
            }

            for (int i = 0; i < quantity; i++)
            {
                items.Add(product);
            }

            if (userId != null)
            {
                for (int i = 0; i < quantity; i++)
                {
                    context.CartItems.Add(new CartItem { UserId = userId, ProductId = product.Id });
                }
                context.SaveChanges();
            }

            OnChange?.Invoke();
        }

        public void SetQuantity(Product product, int quantity)
        {
            quantity = Math.Clamp(quantity, 0, MaxQuantity);
            var current = GetQuantity(product);

            if (quantity > current)
            {
                Add(product, quantity - current);
            }
            else if (quantity < current)
            {
                RemoveUnits(product, current - quantity);
            }
        }

        // Pasalina visa preke is krepselio
        public void Remove(Product product)
        {
            SetQuantity(product, 0);
        }

        private void RemoveUnits(Product product, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var index = items.FindLastIndex(p => p.Id == product.Id);
                if (index >= 0)
                {
                    items.RemoveAt(index);
                }
            }

            if (userId != null)
            {
                var rows = context.CartItems
                    .Where(c => c.UserId == userId && c.ProductId == product.Id)
                    .OrderByDescending(c => c.Id)
                    .Take(count)
                    .ToList();
                context.CartItems.RemoveRange(rows);
                context.SaveChanges();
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

        // Is viso vienetu (rodoma meniu ziedelyje)
        public int Count()
        {
            return items.Count;
        }
    }
}