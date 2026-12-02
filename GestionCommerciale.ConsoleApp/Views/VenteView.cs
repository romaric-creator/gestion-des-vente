using GestionCommerciale.ConsoleApp.Controllers;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.ConsoleApp.Views
{
    public class VenteView
    {
        private readonly VenteController _ctrl;

        public VenteView(VenteController ctrl) => _ctrl = ctrl;

        public void AfficherMenu()
        {
            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== VENTES & FACTURES ===");
                Console.ResetColor();
                Console.WriteLine("  1. Lister les ventes");
                Console.WriteLine("  2. Lister les factures");
                Console.WriteLine("  3. Nouvelle vente");
                Console.WriteLine("  0. Retour");
                Console.Write("\nChoix : ");

                switch (Console.ReadLine())
                {
                    case "1": AfficherVentes(); break;
                    case "2": AfficherFactures(); break;
                    case "3": SaisirVente(); break;
                    case "0": continuer = false; break;
                }
            }
        }

        private void AfficherVentes()
        {
            Console.WriteLine("\n--- Liste des ventes ---");
            var ventes = _ctrl.ListerVentes();
            if (!ventes.Any()) Console.WriteLine("Aucune vente.");
            else foreach (var v in ventes) { Console.WriteLine(v); v.Lignes.ForEach(l => Console.WriteLine(l)); }
            Console.ReadLine();
        }

        private void AfficherFactures()
        {
            Console.WriteLine("\n--- Liste des factures ---");
            var factures = _ctrl.ListerFactures();
            if (!factures.Any()) Console.WriteLine("Aucune facture.");
            else factures.ForEach(f => Console.WriteLine(f));
            Console.ReadLine();
        }

        private void SaisirVente()
        {
            Console.Write("ID Client : "); int.TryParse(Console.ReadLine(), out int clientId);
            var lignes = new List<LigneVente>();
            while (true)
            {
                Console.Write("ID Produit (0 pour terminer) : "); int.TryParse(Console.ReadLine(), out int produitId);
                if (produitId == 0) break;
                Console.Write("Quantité : "); int.TryParse(Console.ReadLine(), out int qte);
                lignes.Add(new LigneVente(0, produitId, "", qte, 0));
            }
            if (lignes.Any()) _ctrl.EnregistrerVente(clientId, lignes);
            Console.ReadLine();
        }
    }
}
