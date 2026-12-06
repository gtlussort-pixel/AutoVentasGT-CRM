using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Models;
using AutoVentasGT.Web.Services;
using AutoVentasGT.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize]
public class QuotesController(CrmDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = Policies.UserId(User);
        var q = db.Quotes.AsNoTracking().Include(x => x.Customer).Include(x => x.Seller).Include(x => x.Lines).AsQueryable();
        if (!Policies.IsManager(User)) q = q.Where(x => x.SellerId == user);
        return View(await q.OrderByDescending(x => x.CreatedUtc).ToListAsync());
    }
    public async Task<IActionResult> Create()
    {
        await Options(); return View(new QuoteForm());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(QuoteForm form)
    {
        var vehicle = await db.Vehicles.FirstOrDefaultAsync(x => x.Id == form.VehicleId);
        if (vehicle is null || vehicle.Status != "Disponible") ModelState.AddModelError(nameof(form.VehicleId), "Selecciona un vehículo disponible.");
        if (!await db.Customers.AnyAsync(x => x.Id == form.CustomerId)) ModelState.AddModelError(nameof(form.CustomerId), "Selecciona un cliente válido.");
        if (!ModelState.IsValid) { await Options(); return View(form); }
        // El precio procede del servidor, nunca del formulario del navegador.
        var quote = new Quote { CustomerId = form.CustomerId, SellerId = Policies.UserId(User), Status = "Emitida" };
        quote.Lines.Add(new QuoteLine { VehicleId = vehicle!.Id, OfferedPrice = vehicle.Price });
        db.Quotes.Add(quote);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cotización emitida con precio calculado por el servidor.";
        return RedirectToAction(nameof(Details), new { id = quote.Id });
    }
    public async Task<IActionResult> Details(int id)
    {
        var quote = await db.Quotes.AsNoTracking().Include(x => x.Customer).Include(x => x.Seller)
            .Include(x => x.Lines).ThenInclude(x => x.Vehicle).Include(x => x.Sale).FirstOrDefaultAsync(x => x.Id == id);
        if (quote is null) return NotFound();
        if (!Policies.IsManager(User) && quote.SellerId != Policies.UserId(User)) return Forbid();
        return View(quote);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var q = await db.Quotes.FindAsync(id);
        if (q is null) return NotFound();
        if (!Policies.IsManager(User) && q.SellerId != Policies.UserId(User)) return Forbid();
        if (!BusinessRules.CanChangeQuote(q.Status, status))
        {
            TempData["Error"] = "No se permite la transición solicitada.";
            return RedirectToAction(nameof(Details), new { id });
        }
        q.Status = status;
        await db.SaveChangesAsync();
        TempData["Ok"] = "Estado actualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }
    [Authorize(Roles = "Administrador,Gerente Comercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmSale(int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var q = await db.Quotes.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (q is null) return NotFound();
        if (q.Status is "Aceptada" or "Rechazada" || q.Lines.Count != 1)
        {
            TempData["Error"] = "La cotización no es elegible para convertirla en venta.";
            return RedirectToAction(nameof(Details), new { id });
        }
        var line = q.Lines.Single();
        var vehicle = await db.Vehicles.FirstAsync(x => x.Id == line.VehicleId);
        if (!BusinessRules.CanConfirmSale(q.Status, q.Lines.Count, vehicle.Status, await db.Sales.AnyAsync(x => x.VehicleId == vehicle.Id)))
        {
            TempData["Error"] = "Vehículo no disponible o vendido anteriormente.";
            return RedirectToAction(nameof(Details), new { id });
        }
        q.Status = "Aceptada"; vehicle.Status = "Vendido";
        db.Sales.Add(new Sale { QuoteId = q.Id, VehicleId = vehicle.Id, SellerId = q.SellerId, Amount = line.OfferedPrice });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Ok"] = "Venta registrada; vehículo retirado del inventario disponible.";
        return RedirectToAction(nameof(Details), new { id });
    }
    private async Task Options()
    {
        ViewBag.ClientOptions = new SelectList(await db.Customers.OrderBy(x => x.FullName).ToListAsync(), "Id", "FullName");
        ViewBag.VehicleOptions = new SelectList(await db.Vehicles.Where(x => x.Status == "Disponible").OrderBy(x => x.Brand).ToListAsync(), "Id", "Vin");
    }
}
