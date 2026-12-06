using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AutoVentasGT.Web.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(90)] public string FullName { get; set; } = "";
}

public class Customer
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, Phone, StringLength(25)] public string Phone { get; set; } = "";
    [Required, StringLength(20)] public string Category { get; set; } = "Potencial";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
}

public class Interaction
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string UserId { get; set; } = "";
    [Required, StringLength(30)] public string Channel { get; set; } = "Llamada";
    [Required, StringLength(800)] public string Notes { get; set; } = "";
    public DateTime OccurredUtc { get; set; } = DateTime.UtcNow;
}

public class Prospect
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Title { get; set; } = "";
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    [Required, StringLength(25)] public string Stage { get; set; } = "Nuevo";
    [Required] public string AssignedUserId { get; set; } = "";
    public ApplicationUser? AssignedUser { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public class Vehicle
{
    public int Id { get; set; }
    [Required, StringLength(17, MinimumLength = 17)] public string Vin { get; set; } = "";
    [Required, StringLength(60)] public string Brand { get; set; } = "";
    [Required, StringLength(60)] public string Model { get; set; } = "";
    [Range(1980, 2100)] public int Year { get; set; }
    [Range(typeof(decimal), "0.01", "100000000.00")] public decimal Price { get; set; }
    [Required, StringLength(15)] public string Status { get; set; } = "Disponible";
    [StringLength(300)] public string Notes { get; set; } = "";
}

public class Quote
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    [Required] public string SellerId { get; set; } = "";
    public ApplicationUser? Seller { get; set; }
    [Required, StringLength(20)] public string Status { get; set; } = "Emitida";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public ICollection<QuoteLine> Lines { get; set; } = new List<QuoteLine>();
    public Sale? Sale { get; set; }
    public decimal Total => Lines.Sum(x => x.OfferedPrice);
}

public class QuoteLine
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public Quote Quote { get; set; } = null!;
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public decimal OfferedPrice { get; set; }
}

public class Sale
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public Quote Quote { get; set; } = null!;
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public string SellerId { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime SoldUtc { get; set; } = DateTime.UtcNow;
}
