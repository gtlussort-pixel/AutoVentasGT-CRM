using System.ComponentModel.DataAnnotations;

namespace AutoVentasGT.Web.ViewModels;

public class LoginForm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
public class CustomerForm
{
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, Phone, StringLength(25)] public string Phone { get; set; } = "";
    [Required] public string Category { get; set; } = "Potencial";
}
public class InteractionForm
{
    public int CustomerId { get; set; }
    [Required] public string Channel { get; set; } = "Llamada";
    [Required, StringLength(800)] public string Notes { get; set; } = "";
}
public class ProspectForm
{
    [Required, StringLength(120)] public string Title { get; set; } = "";
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    [Required] public string Stage { get; set; } = "Nuevo";
    public string? AssignedUserId { get; set; }
}
public class VehicleForm
{
    [Required, StringLength(17, MinimumLength=17)] public string Vin { get; set; } = "";
    [Required, StringLength(60)] public string Brand { get; set; } = "";
    [Required, StringLength(60)] public string Model { get; set; } = "";
    [Range(1980, 2100)] public int Year { get; set; } = 2026;
    [Range(typeof(decimal), "0.01", "100000000.00")] public decimal Price { get; set; }
    [Required] public string Status { get; set; } = "Disponible";
    [StringLength(300)] public string Notes { get; set; } = "";
}
public class QuoteForm
{
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    [Range(1, int.MaxValue)] public int VehicleId { get; set; }
}
public class UserForm
{
    [Required, StringLength(90)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(10)] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = "Vendedor";
}
public class RoleForm
{
    [Required] public string Role { get; set; } = "Vendedor";
}

public record UserRoleRow(AutoVentasGT.Web.Models.ApplicationUser User, string Role);
