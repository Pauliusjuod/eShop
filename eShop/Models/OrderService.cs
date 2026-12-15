using Microsoft.EntityFrameworkCore;

namespace eShop.Models
{
    public class OrderService
    {
        private readonly AppDbContext context;

        public OrderService(AppDbContext context)
        {
            this.context = context;
        }

        public void PlaceOrder(string? userId, string customerName, string address, List<Product> cartItems)
        {
            var order = new Order
            {
                UserId = userId,
                CustomerName = customerName,
                Address = address,
                Total = cartItems.Sum(p => p.Price)
            };

            foreach (var product in cartItems)
            {
                order.Items.Add(new OrderItem
                {
                    ProductName = product.Name,
                    Price = product.Price
                });
            }

            context.Orders.Add(order);
            context.SaveChanges();
        }

        public List<Order> GetOrdersForUser(string userId)
        {
            return context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
    }
}