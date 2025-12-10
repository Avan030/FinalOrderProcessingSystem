using Microsoft.AspNetCore.Mvc;
using OrderSystem.Api.DTOs;
using OrderSystem.Shared.Models;
using OrderSystem.Api.Services;
using OrderSystem.Api.Services;

namespace OrderSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly CosmosOrderRepository _orderService;
    private readonly IEventPublisher _publisher;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        CosmosOrderRepository orderService,
        IEventPublisher publisher,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _publisher = publisher;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var order = new Order
            {
                CustomerName = dto.CustomerName,
                Product = dto.Product,
                Quantity = dto.Quantity
            };

            var created = await _orderService.CreateAsync(order);

            await _publisher.PublishOrderCreatedAsync(created);

            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating order");
            return StatusCode(500, "An internal server error occurred.");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        try
        {
            var order = await _orderService.GetAsync(id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving order");
            return StatusCode(500, "Internal server error.");
        }
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        try
        {
            var list = await _orderService.GetAllAsync();
            return Ok(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while listing orders");
            return StatusCode(500, "Internal server error.");
        }
    }
}
