using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using Xunit;

namespace Application.Tests
{
    public class CreateOrderHandlerTests
    {
        [Fact]
        public async Task Handle_AddsOrderAndReturnsId()
        {
            var mockRepo = new Mock<IOrderRepository>();
            mockRepo.Setup(r => r.AddAsync(It.IsAny<Order>())).Returns(Task.CompletedTask);

            var handler = new CreateOrderHandler(mockRepo.Object);

            var cmd = new CreateOrderCommand("cust1", new List<CreateOrderItemDto> {
                new CreateOrderItemDto("p1", 10m, 1)
            });

            var id = await handler.Handle(cmd, CancellationToken.None);

            Assert.IsType<Guid>(id);
            mockRepo.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Once);
        }
    }
}
