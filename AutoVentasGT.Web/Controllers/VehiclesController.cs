using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Models;
using AutoVentasGT.Web.Services;
using AutoVentasGT.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize]
public class VehiclesController(CrmDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var query = db.Vehicles.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Brand.Contains(q) || x.Model.Contains(q) || x.Vin.Contains(q));
        ViewBag.Query = q;
        return View(await query.OrderBy(x => x.Brand).ThenBy(x => x.Model).ToListAsync());
    }
    [Authorize(Roles = "Administrador,Gerente Comercial")]
    public IActionResult Create() => View("Form", new VehicleForm());
    [Authorize(Roles = "Administrador,Gerente Comercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleForm form)
    {
        await ValidateForm(form, null);
        if (!ModelState.IsValid) return View("Form", form);
        db.Vehicles.Add(new Vehicle { Vin = form.Vin.Trim().ToUpperInvariant(), Brand = form.Brand.Trim(), Model = form.Model.Trim(), Year = form.Year, Price = form.Price, Status = form.Status, Notes = form.Notes.Trim() });
        await db.SaveChangesAsync();
        TempData["Ok"] = "Vehículo registrado.";
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrador,Gerente Comercial")]
    public async Task<IActionResult> Edit(int id)
    {
        var v = await db.Vehicles.FindAsync(id);
        return v is null ? NotFound() : View("Form", new VehicleForm { Vin = v.Vin, Brand = v.Brand, Model = v.Model, Year = v.Year, Price = v.Price, Status = v.Status, Notes = v.Notes });
    }
    [Authorize(Roles = "Administrador,Gerente Comercial"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VehicleForm form)
    {
        var v = await db.Vehicles.FindAsync(id);
        if (v is null) return NotFound();
        await ValidateForm(form, id);
        if (!BusinessRules.CanSetVehicleStatus(await db.Sales.AnyAsync(x => x.VehicleId == id), form.Status))
            ModelState.AddModelError(nameof(form.Status), "No se puede reactivar un vehículo con una venta registrada.");
        if (!ModelState.IsValid) return View("Form", form);
        v.Vin = form.Vin.Trim().ToUpperInvariant(); v.Brand = form.Brand.Trim(); v.Model = form.Model.Trim();
        v.Year = form.Year; v.Price = form.Price; v.Status = form.Status; v.Notes = form.Notes.Trim();
        await db.SaveChangesAsync();
        TempData["Ok"] = "Vehículo actualizado.";
        return RedirectToAction(nameof(Index));
    }
    private async Task ValidateForm(VehicleForm f, int? id)
    {
        if (!Policies.VehicleStates.Contains(f.Status)) ModelState.AddModelError(nameof(f.Status), "Estado inválido.");
        var vin = (f.Vin ?? "").Trim().ToUpperInvariant();
        if (await db.Vehicles.AnyAsync(x => x.Vin == vin && (!id.HasValue || x.Id != id.Value)))
            ModelState.AddModelError(nameof(f.Vin), "El VIN ya está registrado.");
    }
}
