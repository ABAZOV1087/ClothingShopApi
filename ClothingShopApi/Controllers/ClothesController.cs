using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClothingShopApi.Data;
using ClothingShopApi.DTO;

namespace ClothingShopApi.Controllers;

[ApiController]
[Route("api/clothes")]
public class ClothesController : ControllerBase
{
    private readonly ShopDbContext _context;

    public ClothesController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClothingResponseDto>>> GetAll()
    {
        var items = await _context.Clothes
            .Include(c => c.Sizes)
            .Where(c => c.IsAvailable)
            .Select(c => new ClothingResponseDto(
                c.Id,
                c.Name,
                c.Price,
                c.Description,
                c.PurchaseCount,
                c.ClothingType,
                c.IsAvailable,
                c.Sizes.Select(s => new SizeResponseDto(s.Id, s.LetterSize, s.NumericSize, s.AvailableQuantity)).ToList()
            ))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<ClothingResponseDto>>> SearchByName([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { message = "Строка поиска не может быть пустой" });

        var items = await _context.Clothes
            .Include(c => c.Sizes)
            .Where(c => c.IsAvailable && c.Name.ToLower().Contains(query.ToLower()))
            .Select(c => new ClothingResponseDto(
                c.Id,
                c.Name,
                c.Price,
                c.Description,
                c.PurchaseCount,
                c.ClothingType,
                c.IsAvailable,
                c.Sizes.Select(s => new SizeResponseDto(s.Id, s.LetterSize, s.NumericSize, s.AvailableQuantity)).ToList()
            ))
            .ToListAsync();

        return Ok(items);
    }

    [HttpPatch("sizes/{sizeId:int}/quantity")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> UpdateSizeQuantity(int sizeId, [FromQuery] int quantity)
    {
        if (quantity < 0)
            return BadRequest(new { message = "Количество не может быть отрицательным" });

        var size = await _context.ClothingSizes.FindAsync(sizeId);
        if (size == null)
            return NotFound(new { message = "Размер не найден" });

        size.AvailableQuantity = quantity;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Количество товара обновлено", sizeId = size.Id, availableQuantity = size.AvailableQuantity });
    }

    [HttpPatch("{id:int}/hide")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> HideFromSale(int id)
    {
        var clothing = await _context.Clothes.FindAsync(id);
        if (clothing == null)
            return NotFound(new { message = "Товар не найден" });

        clothing.IsAvailable = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Товар убран из продажи", id = clothing.Id });
    }

    [HttpPatch("{id:int}/restore")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> ReturnToSale(int id)
    {
        var clothing = await _context.Clothes.FindAsync(id);
        if (clothing == null)
            return NotFound(new { message = "Товар не найден" });

        clothing.IsAvailable = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Товар возвращен в продажу", id = clothing.Id });
    }
}