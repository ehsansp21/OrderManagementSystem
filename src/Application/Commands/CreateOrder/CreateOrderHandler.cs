using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.CreateOrder
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, System.Guid>
    {
        private readonly IOrderRepository _repo;

        public CreateOrderHandler(IOrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<System.Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var items = request.Items.Select(i => new OrderItem(i.ProductId, i.Price, i.Quantity));
            var order = new Order(request.CustomerId, items);

            await _repo.AddAsync(order);
            return order.Id;
        }
    }
}
