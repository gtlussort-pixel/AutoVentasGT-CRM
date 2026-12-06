using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize(Roles = "Administrador,Gerente Comercial")]
public class ReportsController(CrmDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var start = (from ?? DateTime.UtcNow.AddDays(-30)).Date;
        var end = (to ?? DateTime.UtcNow).Date.AddDays(1);
        if (end <= start) { TempData["Error"] = "El rango de fechas no es válido."; return RedirectToAction("Index", "Home"); }
        var sales = await db.Sales.AsNoTracking().Where(x => x.SoldUtc >= start && x.SoldUtc < end).ToListAsync();
        var quotes = await db.Quotes.AsNoTracking().Where(x => x.CreatedUtc >= start && x.CreatedUtc < end).ToListAsync();
        var sellers = await db.Users.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.FullName);
        ViewBag.From = start.ToString("yyyy-MM-dd"); ViewBag.To = end.AddDays(-1).ToString("yyyy-MM-dd");
        ViewBag.Total = sales.Sum(x => x.Amount);
        ViewBag.Count = sales.Count;
        ViewBag.Conversion = quotes.Count == 0 ? 0 : Math.Round(100.0 * quotes.Count(x => x.Status == "Aceptada") / quotes.Count, 1);
        ViewBag.BySeller = sales.GroupBy(x => x.SellerId).Select(g => new SellerSummary(sellers.GetValueOrDefault(g.Key, "Usuario"), g.Count(), g.Sum(x => x.Amount))).OrderByDescending(x => x.Total).ToList();
        var allVehicleSales = await db.Sales.AsNoTracking().Include(x => x.Vehicle).ToListAsync();
        ViewBag.ByVehicle = allVehicleSales.GroupBy(x => new { x.Vehicle.Brand, x.Vehicle.Model })
            .Select(g => new VehicleSummary(g.Key.Brand, g.Key.Model, g.Count())).OrderByDescending(x => x.Count).Take(8).ToList();
        ViewBag.Funnel = await db.Prospects.GroupBy(x => x.Stage).Select(g => new StageSummary(g.Key, g.Count())).ToListAsync();
        return View();
    }
    public record SellerSummary(string Name, int Count, decimal Total);
    public record VehicleSummary(string Brand, string Model, int Count);
    public record StageSummary(string Stage, int Count);
}
