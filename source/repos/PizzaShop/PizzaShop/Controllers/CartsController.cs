using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaShop.Models;

namespace PizzaShop.Controllers;

[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "Basic")]
[ApiController]
public class CartsController : ControllerBase
{
    private readonly DemoPizzaContext _context;

    public CartsController(DemoPizzaContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<CartItem>> AddToCart(CartItem cartItem)
    {
        cartItem.Id = 0; // Ensure Id is 0 before adding
        cartItem.OrderId = null;
        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(AddToCart), new { id = cartItem.Id }, cartItem);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var cartItem = await _context.CartItems.FindAsync(id);
        if (cartItem == null) return NotFound();

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
