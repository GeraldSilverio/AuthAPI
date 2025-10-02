using Microsoft.AspNetCore.Identity;


namespace AuthAPI.Infraestructure.Entities
{
    public sealed class ApplicationRole : IdentityRole
    {
        public string Description { get; set; } = string.Empty;
    }
}
