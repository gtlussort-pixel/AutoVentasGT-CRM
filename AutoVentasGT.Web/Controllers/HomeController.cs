using AutoVentasGT.Web.Data;
using AutoVentasGT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Controllers;

[Authorize]
public class HomeController(CrmDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var mine = Policies.UserId(User);
        var manager = Policies.IsManager(User);
        ViewBag.Clients = await db.Customers.CountAsync();
        ViewBag.Prospects = await db.Prospects.CountAsync(x => manager || x.AssignedUserId == mine);
        ViewBag.Available = await db.Vehicles.CountAsync(x => x.Status == "Disponible");
        ViewBag.Quotes = await db.Quotes.CountAsync(x => (manager || x.SellerId == mine) && x.Status != "Aceptada" && x.Status != "Rechazada");
        ViewBag.Sales = await db.Sales.CountAsync(x => manager || x.SellerId == mine);
        return View();
    }
    [AllowAnonymous] public IActionResult Error() => View();
}
