using Microsoft.AspNetCore.Authentication;

namespace PizzaShop.Security.Authentication
{
    public class BasicAuthenticationOptions : AuthenticationSchemeOptions
    {
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "password123";
    }
}
