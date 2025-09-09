using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaShop.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    [NotMapped]
    public List<CartItem> Items { get; set; }
}
