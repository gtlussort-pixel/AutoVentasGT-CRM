using AutoVentasGT.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutoVentasGT.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<CrmDbContext>();
        await db.Database.EnsureCreatedAsync(); // MVP académico: no sustituye migraciones en producción.
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Administrador", "Gerente Comercial", "Vendedor" })
            if (!await roles.RoleExistsAsync(role))
                Ensure(await roles.CreateAsync(new IdentityRole(role)), $"creación del rol {role}");

        const string adminEmail = "admin@autoventasgt.local";
        var admin = await users.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            var password = Environment.GetEnvironmentVariable("CRM_ADMIN_PASSWORD");
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Primera ejecución: defina CRM_ADMIN_PASSWORD con una clave robusta antes de iniciar.");
            admin = new ApplicationUser { FullName = "Administrador de demostración", UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            Ensure(await users.CreateAsync(admin, password), "alta de administrador");
            Ensure(await users.AddToRoleAsync(admin, "Administrador"), "asignación de rol administrador");
        }
        if (!await db.Vehicles.AnyAsync())
        {
            db.Vehicles.AddRange(
                new Vehicle { Vin = "1HGCM82633A004352", Brand = "Honda", Model = "Civic", Year = 2023, Price = 128000, Status = "Disponible", Notes = "Unidad ficticia para demostración" },
                new Vehicle { Vin = "1FTRX18W1XNA00001", Brand = "Ford", Model = "Ranger", Year = 2022, Price = 185000, Status = "Disponible", Notes = "Unidad ficticia para demostración" },
                new Vehicle { Vin = "KMHCT4AE1GU000001", Brand = "Hyundai", Model = "Accent", Year = 2021, Price = 89000, Status = "Disponible", Notes = "Unidad ficticia para demostración" });
            await db.SaveChangesAsync();
        }
    }
    private static void Ensure(IdentityResult result, string action)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException($"Error en {action}: {string.Join("; ", result.Errors.Select(x => x.Description))}");
    }
}
