using MediatR;
using System.Collections.Generic;

namespace OrderManagement.Application.Commands.CreateOrder
{
    public record CreateOrderCommand(string CustomerId, List<CreateOrderItemDto> Items) : IRequest<System.Guid>;
    public record CreateOrderItemDto(string ProductId, decimal Price, int Quantity);
}
