using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Models;
using AutoVentasGT.Web.Services;
using AutoVentasGT.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize]
public class CustomersController(CrmDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var query = db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.FullName.Contains(q) || x.Email.Contains(q));
        ViewBag.Query = q;
        return View(await query.OrderBy(x => x.FullName).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var c = await db.Customers.Include(x => x.Interactions).FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : View(c);
    }
    public IActionResult Create() => View("Form", new CustomerForm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerForm form)
    {
        ValidateCategory(form);
        if (!ModelState.IsValid) return View("Form", form);
        db.Customers.Add(new Customer { FullName = form.FullName.Trim(), Email = form.Email.Trim(), Phone = form.Phone.Trim(), Category = form.Category });
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cliente creado correctamente.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var c = await db.Customers.FindAsync(id);
        return c is null ? NotFound() : View("Form", new CustomerForm { FullName = c.FullName, Email = c.Email, Phone = c.Phone, Category = c.Category });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerForm form)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        ValidateCategory(form);
        if (!ModelState.IsValid) return View("Form", form);
        c.FullName = form.FullName.Trim(); c.Email = form.Email.Trim(); c.Phone = form.Phone.Trim(); c.Category = form.Category;
        await db.SaveChangesAsync();
        TempData["Ok"] = "Datos del cliente actualizados.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInteraction(InteractionForm form)
    {
        if (!await db.Customers.AnyAsync(x => x.Id == form.CustomerId)) return NotFound();
        if (!Policies.Channels.Contains(form.Channel) || !ModelState.IsValid)
        {
            TempData["Error"] = "Comprueba el canal y la nota de seguimiento.";
            return RedirectToAction(nameof(Details), new { id = form.CustomerId });
        }
        db.Interactions.Add(new Interaction { CustomerId = form.CustomerId, UserId = Policies.UserId(User), Channel = form.Channel, Notes = form.Notes.Trim() });
        await db.SaveChangesAsync();
        TempData["Ok"] = "Interacción registrada.";
        return RedirectToAction(nameof(Details), new { id = form.CustomerId });
    }
    private void ValidateCategory(CustomerForm f)
    {
        if (!Policies.Categories.Contains(f.Category)) ModelState.AddModelError(nameof(f.Category), "Clasificación no válida.");
    }
}
