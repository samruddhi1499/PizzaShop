using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaShop.Models;

namespace PizzaShop.Controllers;

[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "Basic")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly DemoPizzaContext _context;

    public OrdersController(DemoPizzaContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> PlaceOrder(Order order)
    {
        // Set order date
        order.OrderDate = DateTime.UtcNow;

        // Save order to generate order.Id
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(); // ✅ Order saved and order.Id generated

        // Update existing CartItems with generated OrderId
        if (order.Items != null && order.Items.Any())
        {
            foreach (var item in order.Items)
            {
                // Find the existing CartItem by matching PizzaId, Type, and Size
                var existingCartItem = await _context.CartItems
                    .FirstOrDefaultAsync(c =>
                        c.PizzaId == item.PizzaId &&
                        c.Type == item.Type &&
                        c.Size == item.Size &&
                        c.OrderId == null); // Ensure it's unassigned

                if (existingCartItem != null)
                {
                    // Update only the OrderId for existing cart items
                    existingCartItem.OrderId = order.Id;

                    // Attach and update only the OrderId
                    _context.CartItems.Attach(existingCartItem);
                    _context.Entry(existingCartItem).Property(c => c.OrderId).IsModified = true;
                }
            }
            await _context.SaveChangesAsync(); // ✅ Save updated CartItems
        }

        // Return the order with the updated cart items
        return CreatedAtAction(nameof(PlaceOrder), new { id = order.Id }, order);
    }



}
