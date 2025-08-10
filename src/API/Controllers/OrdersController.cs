using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using MediatR;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IOrderRepository _repo;

        public OrdersController(IMediator mediator, IOrderRepository repo)
        {
            _mediator = mediator;
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand cmd)
        {
            var id = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var order = await _repo.GetByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
