namespace PizzaShop.Models;

public class CartItem
{
    public int Id { get; set; }
    public int PizzaId { get; set; }
    public string Type { get; set; }
    public string Size { get; set; }
    public int Quantity { get; set; }
    public int? OrderId { get; set; }
}

