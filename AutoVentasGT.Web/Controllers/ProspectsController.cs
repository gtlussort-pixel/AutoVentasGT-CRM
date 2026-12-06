using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Models;
using AutoVentasGT.Web.Services;
using AutoVentasGT.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize]
public class ProspectsController(CrmDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var mine = Policies.UserId(User);
        var query = db.Prospects.AsNoTracking().Include(x => x.Customer).Include(x => x.AssignedUser).AsQueryable();
        if (!Policies.IsManager(User)) query = query.Where(x => x.AssignedUserId == mine);
        return View(await query.OrderByDescending(x => x.CreatedUtc).ToListAsync());
    }
    public async Task<IActionResult> Create()
    {
        await Options(); return View("Form", new ProspectForm { AssignedUserId = Policies.UserId(User) });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProspectForm form)
    {
        await ValidateForm(form);
        if (!ModelState.IsValid) { await Options(); return View("Form", form); }
        db.Prospects.Add(new Prospect { Title = form.Title.Trim(), CustomerId = form.CustomerId, Stage = form.Stage,
            AssignedUserId = Policies.IsManager(User) ? form.AssignedUserId! : Policies.UserId(User) });
        await db.SaveChangesAsync();
        TempData["Ok"] = "Prospecto registrado.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Prospects.FindAsync(id);
        if (p is null) return NotFound();
        if (!Policies.IsManager(User) && p.AssignedUserId != Policies.UserId(User)) return Forbid();
        await Options();
        return View("Form", new ProspectForm { Title = p.Title, CustomerId = p.CustomerId, Stage = p.Stage, AssignedUserId = p.AssignedUserId });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProspectForm form)
    {
        var p = await db.Prospects.FindAsync(id);
        if (p is null) return NotFound();
        if (!Policies.IsManager(User) && p.AssignedUserId != Policies.UserId(User)) return Forbid();
        await ValidateForm(form);
        if (!ModelState.IsValid) { await Options(); return View("Form", form); }
        p.Title = form.Title.Trim(); p.CustomerId = form.CustomerId; p.Stage = form.Stage;
        if (Policies.IsManager(User)) p.AssignedUserId = form.AssignedUserId!;
        await db.SaveChangesAsync();
        TempData["Ok"] = "Prospecto actualizado.";
        return RedirectToAction(nameof(Index));
    }
    private async Task ValidateForm(ProspectForm f)
    {
        if (!Policies.Stages.Contains(f.Stage)) ModelState.AddModelError(nameof(f.Stage), "Etapa inválida.");
        if (!await db.Customers.AnyAsync(x => x.Id == f.CustomerId)) ModelState.AddModelError(nameof(f.CustomerId), "Selecciona un cliente existente.");
        if (Policies.IsManager(User))
        {
            var assigned = string.IsNullOrEmpty(f.AssignedUserId) ? null : await users.FindByIdAsync(f.AssignedUserId);
            if (assigned is null || !(await users.IsInRoleAsync(assigned, "Vendedor") || await users.IsInRoleAsync(assigned, "Gerente Comercial") || await users.IsInRoleAsync(assigned, "Administrador")))
                ModelState.AddModelError(nameof(f.AssignedUserId), "Selecciona un usuario autorizado.");
        }
    }
    private async Task Options()
    {
        ViewBag.ClientOptions = new SelectList(await db.Customers.OrderBy(x => x.FullName).ToListAsync(), "Id", "FullName");
        var all = await users.Users.OrderBy(x => x.FullName).ToListAsync();
        ViewBag.UserOptions = new SelectList(all, "Id", "FullName");
    }
}
