
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;

namespace GestionCommerciale.ConsoleApp
{
    public static class DataSeeder
    {
        public static void Initialiser(
            IProduitService produitService,
            IClientService clientService,
            IFournisseurService fournisseurService)
        {
            // Produits de démonstration
            if (produitService.ObtenirTous().Count == 0)
            {
                produitService.Ajouter(new Produit
                {
                    Id = 1,
                    Reference = "P001",
                    Designation = "Ordinateur HP",
                    PrixUnitaire = 350000,
                    QuantiteStock = 10,
                    SeuilAlerte = 3
                });

                produitService.Ajouter(new Produit
                {
                    Id = 2,
                    Reference = "P002",
                    Designation = "Souris sans fil",
                    PrixUnitaire = 10000,
                    QuantiteStock = 25,
                    SeuilAlerte = 5
                });

                produitService.Ajouter(new Produit
                {
                    Id = 3,
                    Reference = "P003",
                    Designation = "Clavier",
                    PrixUnitaire = 15000,
                    QuantiteStock = 15,
                    SeuilAlerte = 4
                });
            }

            // Clients de démonstration
            if (clientService.ObtenirTous().Count == 0)
            {
                clientService.Ajouter(new Client
                {
                    Nom = "Alice",
                    Telephone = "699000001",
                    Email = "alice@gmail.com",
                    Adresse = "Douala"
                });

                clientService.Ajouter(new Client
                {
                    Nom = "Bernard",
                    Telephone = "677000002",
                    Email = "bernard@gmail.com",
                    Adresse = "Yaoundé"
                });
            }

            // Fournisseurs de démonstration
            if (fournisseurService.ObtenirTous().Count == 0)
            {
                fournisseurService.Ajouter(new Fournisseur
                {
                    NomEntreprise = "Tech Cameroun",
                    NomResponsable = "Paul",
                    Telephone = "690000003",
                    Email = "tech@gmail.com",
                    Adresse = "Douala"
                });

                fournisseurService.Ajouter(new Fournisseur
                {
                    NomEntreprise = "Informatique Plus",
                    NomResponsable = "Jean",
                    Telephone = "680000004",
                    Email = "info@gmail.com",
                    Adresse = "Yaoundé"
                });
            }
        }
    }
}
