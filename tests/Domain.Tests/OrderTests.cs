using OrderManagement.Domain.Entities;
using Xunit;

namespace Domain.Tests
{
    public class OrderTests
    {
        [Fact]
        public void CreatingOrder_CalculatesTotal()
        {
            var items = new[] { new OrderItem("p1", 10m, 2), new OrderItem("p2", 5m, 1) };
            var order = new Order("c1", items);
            Assert.Equal(25m, order.Total);
        }
    }
}
