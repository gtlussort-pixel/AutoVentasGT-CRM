using AutoVentasGT.Web.Models;
using AutoVentasGT.Web.Services;
using AutoVentasGT.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class UsersController(UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var list = await users.Users.OrderBy(x => x.FullName).ToListAsync();
        var rows = new List<UserRoleRow>();
        foreach (var user in list) rows.Add(new UserRoleRow(user, (await users.GetRolesAsync(user)).FirstOrDefault() ?? "Sin rol"));
        return View(rows);
    }
    public IActionResult Create() => View(new UserForm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserForm form)
    {
        if (!Policies.Roles.Contains(form.Role)) ModelState.AddModelError(nameof(form.Role), "Rol inválido.");
        if (!ModelState.IsValid) return View(form);
        var user = new ApplicationUser { FullName = form.FullName.Trim(), UserName = form.Email.Trim(), Email = form.Email.Trim(), EmailConfirmed = true };
        var result = await users.CreateAsync(user, form.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(form);
        }
        var roleResult = await users.AddToRoleAsync(user, form.Role);
        if (!roleResult.Succeeded)
        {
            await users.DeleteAsync(user);
            ModelState.AddModelError("", "No se pudo asignar el rol; se revirtió la creación del usuario.");
            return View(form);
        }
        TempData["Ok"] = "Cuenta creada.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, RoleForm form)
    {
        if (!Policies.Roles.Contains(form.Role)) return BadRequest();
        var target = await users.FindByIdAsync(id);
        if (target is null) return NotFound();
        var old = await users.GetRolesAsync(target);
        if (old.Contains("Administrador") && form.Role != "Administrador" && (await users.GetUsersInRoleAsync("Administrador")).Count <= 1)
        {
            TempData["Error"] = "Debe existir al menos un administrador.";
            return RedirectToAction(nameof(Index));
        }
        // Para el MVP cada usuario tiene un único rol principal.
        var removal = await users.RemoveFromRolesAsync(target, old);
        if (!removal.Succeeded) { TempData["Error"] = "No se pudo actualizar el rol."; return RedirectToAction(nameof(Index)); }
        var result = await users.AddToRoleAsync(target, form.Role);
        if (!result.Succeeded)
        {
            await users.AddToRolesAsync(target, old);
            TempData["Error"] = "No se pudo asignar el rol; se intentó restaurar el anterior.";
        }
        else TempData["Ok"] = "Rol actualizado. La sesión existente del usuario puede requerir nuevo ingreso.";
        return RedirectToAction(nameof(Index));
    }
}
