namespace AutoVentasGT.Web.Services;

/// <summary>Reglas puras del dominio, reutilizadas por controladores y pruebas.</summary>
public static class BusinessRules
{
    public static bool IsAllowedStage(string? stage) => Policies.Stages.Contains(stage ?? "");
    public static bool IsAllowedCategory(string? category) => Policies.Categories.Contains(category ?? "");
    public static bool CanChangeQuote(string current, string next) =>
        (current == "Emitida" || current == "Seguimiento") &&
        (next == "Seguimiento" || next == "Rechazada");
    public static bool CanConfirmSale(string status, int lineCount, string vehicleStatus, bool saleExists) =>
        (status == "Emitida" || status == "Seguimiento") &&
        lineCount == 1 && vehicleStatus == "Disponible" && !saleExists;
    public static bool CanSetVehicleStatus(bool saleExists, string status) =>
        !saleExists || status == "Vendido";
    public static decimal CalculateTotal(IEnumerable<decimal> prices) => prices.Sum();
}
