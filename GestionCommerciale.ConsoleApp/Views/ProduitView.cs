using GestionCommerciale.ConsoleApp.Controllers;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.ConsoleApp.Views
{
    public class ProduitView
    {
        private readonly ProduitController _ctrl;

        public ProduitView(ProduitController ctrl) => _ctrl = ctrl;

        public void AfficherMenu()
        {
            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== GESTION DES PRODUITS & STOCKS ===");
                Console.ResetColor();
                Console.WriteLine("  1. Lister tous les produits");
                Console.WriteLine("  2. Ajouter un produit");
                Console.WriteLine("  3. Modifier un produit");
                Console.WriteLine("  4. Supprimer un produit");
                Console.WriteLine("  5. Rechercher un produit");
                Console.WriteLine("  6. Entrée stock");
                Console.WriteLine("  7. Alertes stock faible");
                Console.WriteLine("  0. Retour");
                Console.Write("\nChoix : ");

                switch (Console.ReadLine())
                {
                    case "1": AfficherListe(_ctrl.ListerProduits()); break;
                    case "2": SaisirAjouter(); break;
                    case "3": SaisirModifier(); break;
                    case "4": SaisirSupprimer(); break;
                    case "5": SaisirRecherche(); break;
                    case "6": SaisirEntreeStock(); break;
                    case "7": AfficherAlertes(); break;
                    case "0": continuer = false; break;
                }
            }
        }

        private void AfficherListe(List<Produit> produits)
        {
            Console.WriteLine("\n--- Liste des produits ---");
            if (!produits.Any()) { Console.WriteLine("Aucun produit."); }
            else produits.ForEach(p => Console.WriteLine(p));
            Console.Write("\nAppuyez sur Entrée...");
            Console.ReadLine();
        }

        private void SaisirAjouter()
        {
            Console.Write("Référence : "); var ref_ = Console.ReadLine() ?? "";
            Console.Write("Désignation : "); var des = Console.ReadLine() ?? "";
            Console.Write("Prix unitaire : "); decimal.TryParse(Console.ReadLine(), out decimal prix);
            Console.Write("Quantité stock : "); int.TryParse(Console.ReadLine(), out int qte);
            Console.Write("Seuil alerte (défaut 5) : ");
            int.TryParse(Console.ReadLine(), out int seuil); if (seuil == 0) seuil = 5;
            _ctrl.AjouterProduit(ref_, des, prix, qte, seuil);
            Console.ReadLine();
        }

        private void SaisirModifier()
        {
            Console.Write("ID du produit à modifier : "); int.TryParse(Console.ReadLine(), out int id);
            Console.Write("Nouvelle référence : "); var ref_ = Console.ReadLine() ?? "";
            Console.Write("Nouvelle désignation : "); var des = Console.ReadLine() ?? "";
            Console.Write("Nouveau prix : "); decimal.TryParse(Console.ReadLine(), out decimal prix);
            Console.Write("Nouveau stock : "); int.TryParse(Console.ReadLine(), out int qte);
            Console.Write("Nouveau seuil : "); int.TryParse(Console.ReadLine(), out int seuil);
            _ctrl.ModifierProduit(id, ref_, des, prix, qte, seuil);
            Console.ReadLine();
        }

        private void SaisirSupprimer()
        {
            Console.Write("ID du produit à supprimer : "); int.TryParse(Console.ReadLine(), out int id);
            _ctrl.SupprimerProduit(id);
            Console.ReadLine();
        }

        private void SaisirRecherche()
        {
            Console.Write("Mot-clé : "); var motCle = Console.ReadLine() ?? "";
            AfficherListe(_ctrl.RechercherProduits(motCle));
        }

        private void SaisirEntreeStock()
        {
            Console.Write("ID du produit : "); int.TryParse(Console.ReadLine(), out int id);
            Console.Write("Quantité à ajouter : "); int.TryParse(Console.ReadLine(), out int qte);
            _ctrl.EntreeStock(id, qte);
            Console.ReadLine();
        }

        private void AfficherAlertes()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n--- PRODUITS EN STOCK FAIBLE ---");
            Console.ResetColor();
            var alertes = _ctrl.ObtenirProduitsEnAlerte();
            if (!alertes.Any()) Console.WriteLine("Aucune alerte.");
            else alertes.ForEach(p => Console.WriteLine(p));
            Console.ReadLine();
        }
    }
}
