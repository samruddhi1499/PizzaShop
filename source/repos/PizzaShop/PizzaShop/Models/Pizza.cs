using System;
using System.Collections.Generic;

namespace PizzaShop.Models;

public partial class Pizza
{
    public int Id { get; set; }

    public string? Type { get; set; }

    public string? Size { get; set; }
}
