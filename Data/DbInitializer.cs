using DabManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await EnsureRoleAsync(roleManager, "Admin");
        await EnsureRoleAsync(roleManager, "User");

        await EnsureUserAsync(userManager, "admin@dab.local", "Admin123!", "Administrateur", "Admin");
        await EnsureUserAsync(userManager, "user@dab.local", "User123!", "Utilisateur", "User");

        if (!await context.Banques.AnyAsync())
        {
            var banque = new Banque
            {
                Code = 1001,
                Nom = "Banque Centrale",
                Email = "contact@banque.local",
                Rue = "Rue principale",
                Ville = "Casablanca"
            };

            var dab1 = new Dab { DabId = "DAB-CASA-01", Localisation = "Centre ville" };
            var dab2 = new Dab { DabId = "DAB-RABAT-01", Localisation = "Gare" };

            var compte1 = new CompteBancaire
            {
                NumeroCompte = "ACC100001",
                Proprietaire = "Client Demo 1",
                Solde = 15000,
                Type = TypeCompte.Courant,
                Banque = banque
            };

            var compte2 = new CompteBancaire
            {
                NumeroCompte = "ACC200001",
                Proprietaire = "Client Demo 2",
                Solde = 25000,
                Type = TypeCompte.Epargne,
                Banque = banque
            };

            context.AddRange(banque, dab1, dab2, compte1, compte2);
            await context.SaveChangesAsync();

            context.CartesBancaires.Add(new CarteBancaire
            {
                NumeroCarte = "CARD100001",
                DateExpiration = DateTime.Today.AddYears(3),
                Active = true,
                CompteBancaireId = compte1.Id
            });

            context.Transactions.AddRange(
                new TransactionRetrait
                {
                    Date = DateTime.Now.AddDays(-2),
                    Libelle = "Retrait DAB",
                    Montant = 500,
                    AvecAgence = false,
                    CompteBancaireId = compte1.Id,
                    DabIdRef = dab1.Id
                },
                new TransactionTransfert
                {
                    Date = DateTime.Now.AddDays(-1),
                    Libelle = "Transfert bancaire",
                    Montant = 1200,
                    NumeroCompteDestinataire = compte2.NumeroCompte,
                    CompteBancaireId = compte1.Id,
                    DabIdRef = dab2.Id
                });
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string role)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> userManager, string email, string password, string fullName, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NomComplet = fullName
            };
            await userManager.CreateAsync(user, password);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
