namespace GestionCommerciale.ConsoleApp.Views
{
    public static class MenuPrincipalView
    {
        public static void AfficherMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║     GESTION COMMERCIALE - MENU PRINCIPAL ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("  1. Gestion des Produits & Stocks");
            Console.WriteLine("  2. Gestion des Clients");
            Console.WriteLine("  3. Gestion des Fournisseurs");
            Console.WriteLine("  4. Ventes & Factures");
            Console.WriteLine("  5. Statistiques Commerciales");
            Console.WriteLine("  0. Quitter");
            Console.Write("\nVotre choix : ");
        }

        public static int LireChoix()
        {
            if (int.TryParse(Console.ReadLine(), out int choix)) return choix;
            return -1;
        }
    }
}
