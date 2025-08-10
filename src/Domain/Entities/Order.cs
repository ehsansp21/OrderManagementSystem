using System;
using System.Collections.Generic;
using System.Linq;

namespace OrderManagement.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public string CustomerId { get; private set; }
        public List<OrderItem> Items { get; private set; } = new();
        public decimal Total => Items.Sum(i => i.Price * i.Quantity);
        public DateTime CreatedAt { get; private set; }

       
        protected Order() { }

        public Order(string customerId, IEnumerable<OrderItem> items)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            Items = items?.ToList() ?? throw new ArgumentNullException(nameof(items));
            CreatedAt = DateTime.UtcNow;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            Items.Add(item);
        }
    }
}
