using GestionCommerciale.ConsoleApp.Controllers;
using GestionCommerciale.ConsoleApp.Views;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Services;

// === Injection de dépendances manuelle ===
var produitRepo = new ProduitRepositoryImplement();
var clientRepo = new ClientRepositoryImplement();
var fournisseurRepo = new FournisseurRepositoryImplement();
var venteRepo = new VenteRepositoryImplement();
var factureRepo = new FactureRepositoryImplement();

var produitService = new ProduitServiceImplement(produitRepo);
var clientService = new ClientServiceImplement(clientRepo);
var fournisseurService = new FournisseurServiceImplement(fournisseurRepo);
var venteService = new VenteServiceImplement(venteRepo, factureRepo, clientRepo, produitRepo);

var produitCtrl = new ProduitController(produitService);
var clientCtrl = new ClientController(clientService);
var fournisseurCtrl = new FournisseurController(fournisseurService);
var venteCtrl = new VenteController(venteService);

// === Données de test (DataSeeder) ===
produitCtrl.AjouterProduit("PRD-001", "Ordinateur Portable Dell", 850.00m, 15, 3);
produitCtrl.AjouterProduit("PRD-002", "Souris USB Logitech", 25.50m, 50, 10);
produitCtrl.AjouterProduit("PRD-003", "Clavier Mécanique", 75.00m, 4, 5);
produitCtrl.AjouterProduit("PRD-004", "Écran 24 pouces", 320.00m, 8, 3);
produitCtrl.AjouterProduit("PRD-005", "Câble HDMI", 12.00m, 3, 5);

clientCtrl.AjouterClient("Ahmed Benali", "0661234567", "ahmed@email.com", "Alger");
clientCtrl.AjouterClient("Fatima Zahra", "0772345678", "fatima@email.com", "Oran");
clientCtrl.AjouterClient("Mohamed Khaled", "0553456789", "mohamed@email.com", "Constantine");

fournisseurCtrl.AjouterFournisseur("TechSupply SARL", "Karim Messaoudi", "0550123456", "techsupply@email.com");
fournisseurCtrl.AjouterFournisseur("ElectroDistrib", "Nadia Bouazza", "0661234000", "electrodistrib@email.com");

// Vente de test
venteCtrl.EnregistrerVente(1, new List<LigneVente>
{
    new() { ProduitId = 1, Quantite = 2 },
    new() { ProduitId = 2, Quantite = 3 }
});

// === Boucle principale ===
var produitView = new ProduitView(produitCtrl);
var clientView = new ClientView(clientCtrl);
var fournisseurView = new FournisseurView(fournisseurCtrl);
var venteView = new VenteView(venteCtrl);
var statsView = new StatistiquesView(venteCtrl, produitCtrl, clientCtrl);

bool running = true;
while (running)
{
    MenuPrincipalView.AfficherMenu();
    switch (MenuPrincipalView.LireChoix())
    {
        case 1: produitView.AfficherMenu(); break;
        case 2: clientView.AfficherMenu(); break;
        case 3: fournisseurView.AfficherMenu(); break;
        case 4: venteView.AfficherMenu(); break;
        case 5: statsView.AfficherStatistiques(); break;
        case 0: running = false; break;
        default: Console.WriteLine("Choix invalide."); break;
    }
}
Console.WriteLine("Au revoir !");
