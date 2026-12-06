using System.Security.Claims;

namespace AutoVentasGT.Web.Services;

public static class Policies
{
    public static bool IsManager(ClaimsPrincipal user) => user.IsInRole("Administrador") || user.IsInRole("Gerente Comercial");
    public static string UserId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public static readonly string[] Stages = ["Nuevo", "Contactado", "Negociación", "Ganado", "Perdido"];
    public static readonly string[] Categories = ["Potencial", "Frecuente", "VIP"];
    public static readonly string[] VehicleStates = ["Disponible", "Reservado", "Vendido"];
    public static readonly string[] Channels = ["Llamada", "Correo", "Visita", "WhatsApp"];
    public static readonly string[] Roles = ["Administrador", "Gerente Comercial", "Vendedor"];
}
