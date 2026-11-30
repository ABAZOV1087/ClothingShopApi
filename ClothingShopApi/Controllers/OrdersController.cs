using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClothingShopApi.Data;
using ClothingShopApi.DTO;
using ClothingShopApi.Models;

namespace ClothingShopApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly ShopDbContext _context;

    public OrdersController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            return BadRequest(new { message = "Заказ не может быть пустым" });

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out int currentUserId))
            return Unauthorized();

        var order = new Order
        {
            UserId = currentUserId,
            CreatedAt = DateTime.UtcNow,
            Status = OrderStatus.Created
        };

        foreach (var item in dto.Items)
        {
            var size = await _context.ClothingSizes
                .Include(s => s.Clothing)
                .FirstOrDefaultAsync(s => s.Id == item.SizeId && s.ClothingId == item.ClothingId);

            if (size == null)
                return NotFound(new { message = $"Размер с ID {item.SizeId} для товара {item.ClothingId} не найден" });

            if (size.AvailableQuantity < item.Quantity)
            {
                return BadRequest(new
                {
                    message = $"Недостаточно товара '{size.Clothing?.Name}' размера {size.LetterSize} на складе. Доступно: {size.AvailableQuantity}"
                });
            }

            size.AvailableQuantity -= item.Quantity;
            if (size.Clothing != null)
            {
                size.Clothing.PurchaseCount += item.Quantity;
            }

            order.Items.Add(new OrderItem
            {
                ClothingId = item.ClothingId,
                ClothingSizeId = item.SizeId,
                Quantity = item.Quantity,
                UnitPrice = size.Clothing?.Price ?? 0m
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Заказ успешно создан", orderId = order.Id });
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMyOrders()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out int currentUserId))
            return Unauthorized();

        return await FetchOrders(o => o.UserId == currentUserId);
    }

    [HttpGet("by-status")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetOrdersByStatus([FromQuery] OrderStatus status)
    {
        return await FetchOrders(o => o.Status == status);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetOrdersByUserId(int userId)
    {
        return await FetchOrders(o => o.UserId == userId);
    }

    [HttpPatch("{orderId:int}/status")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromQuery] OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            return NotFound(new { message = "Заказ не найден" });

        order.Status = status;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Статус заказа обновлен", orderId = order.Id, status = order.Status.ToString() });
    }

    private async Task<ActionResult<List<OrderResponseDto>>> FetchOrders(System.Linq.Expressions.Expression<Func<Order, bool>> predicate)
    {
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.Clothing)
            .Include(o => o.Items)
                .ThenInclude(i => i.ClothingSize)
            .Where(predicate)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderResponseDto(
                o.Id,
                o.CreatedAt,
                o.Status.ToString(),
                o.UserId,
                o.User != null ? o.User.Login : "Unknown",
                o.Items.Select(i => new OrderItemResponseDto(
                    i.ClothingId,
                    i.Clothing != null ? i.Clothing.Name : "Удаленный товар",
                    i.ClothingSize != null ? i.ClothingSize.LetterSize : "-",
                    i.Quantity,
                    i.UnitPrice
                )).ToList(),
                o.Items.Sum(i => i.UnitPrice * i.Quantity)
            ))
            .ToListAsync();

        return Ok(orders);
    }
}
