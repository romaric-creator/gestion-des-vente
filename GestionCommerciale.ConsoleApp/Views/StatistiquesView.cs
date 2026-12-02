using GestionCommerciale.ConsoleApp.Controllers;

namespace GestionCommerciale.ConsoleApp.Views
{
    public class StatistiquesView
    {
        private readonly VenteController _venteCtrl;
        private readonly ProduitController _produitCtrl;
        private readonly ClientController _clientCtrl;

        public StatistiquesView(VenteController venteCtrl, ProduitController produitCtrl, ClientController clientCtrl)
        {
            _venteCtrl = venteCtrl;
            _produitCtrl = produitCtrl;
            _clientCtrl = clientCtrl;
        }

        public void AfficherStatistiques()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== STATISTIQUES COMMERCIALES ===");
            Console.ResetColor();
            Console.WriteLine($"  Nombre de produits    : {_produitCtrl.ListerProduits().Count}");
            Console.WriteLine($"  Nombre de clients     : {_clientCtrl.ListerClients().Count}");
            Console.WriteLine($"  Nombre de ventes      : {_venteCtrl.ListerVentes().Count}");
            Console.WriteLine($"  Chiffre d'affaires    : {_venteCtrl.ChiffreAffaires():C}");
            Console.WriteLine($"\n  Produits en alerte stock ({_produitCtrl.ObtenirProduitsEnAlerte().Count}) :");
            _produitCtrl.ObtenirProduitsEnAlerte().ForEach(p => Console.WriteLine($"    - {p.Designation} (stock: {p.QuantiteStock})"));
            Console.WriteLine("\n  Top 5 produits les plus vendus :");
            _venteCtrl.ProduitsPlusVendus(5).ForEach(x => Console.WriteLine($"    - {x.Item1} : {x.Item2} unités"));
            Console.Write("\nAppuyez sur Entrée...");
            Console.ReadLine();
        }
    }
}
