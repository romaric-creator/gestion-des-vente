using GestionCommerciale.ConsoleApp.Controllers;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.ConsoleApp.Views
{
    public class ClientView
    {
        private readonly ClientController _ctrl;

        public ClientView(ClientController ctrl) => _ctrl = ctrl;

        public void AfficherMenu()
        {
            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== GESTION DES CLIENTS ===");
                Console.ResetColor();
                Console.WriteLine("  1. Lister les clients");
                Console.WriteLine("  2. Ajouter un client");
                Console.WriteLine("  3. Modifier un client");
                Console.WriteLine("  4. Supprimer un client");
                Console.WriteLine("  5. Rechercher un client");
                Console.WriteLine("  0. Retour");
                Console.Write("\nChoix : ");

                switch (Console.ReadLine())
                {
                    case "1": AfficherListe(_ctrl.ListerClients()); break;
                    case "2": SaisirAjouter(); break;
                    case "3": SaisirModifier(); break;
                    case "4": SaisirSupprimer(); break;
                    case "5": SaisirRecherche(); break;
                    case "0": continuer = false; break;
                }
            }
        }

        private void AfficherListe(List<Client> clients)
        {
            Console.WriteLine("\n--- Liste des clients ---");
            if (!clients.Any()) Console.WriteLine("Aucun client.");
            else clients.ForEach(c => Console.WriteLine(c));
            Console.ReadLine();
        }

        private void SaisirAjouter()
        {
            Console.Write("Nom : "); var nom = Console.ReadLine() ?? "";
            Console.Write("Téléphone : "); var tel = Console.ReadLine() ?? "";
            Console.Write("Email : "); var email = Console.ReadLine() ?? "";
            Console.Write("Adresse : "); var adr = Console.ReadLine() ?? "";
            _ctrl.AjouterClient(nom, tel, email, adr);
            Console.ReadLine();
        }

        private void SaisirModifier()
        {
            Console.Write("ID : "); int.TryParse(Console.ReadLine(), out int id);
            Console.Write("Nom : "); var nom = Console.ReadLine() ?? "";
            Console.Write("Téléphone : "); var tel = Console.ReadLine() ?? "";
            Console.Write("Email : "); var email = Console.ReadLine() ?? "";
            Console.Write("Adresse : "); var adr = Console.ReadLine() ?? "";
            _ctrl.ModifierClient(id, nom, tel, email, adr);
            Console.ReadLine();
        }

        private void SaisirSupprimer()
        {
            Console.Write("ID : "); int.TryParse(Console.ReadLine(), out int id);
            _ctrl.SupprimerClient(id);
            Console.ReadLine();
        }

        private void SaisirRecherche()
        {
            Console.Write("Mot-clé : "); var motCle = Console.ReadLine() ?? "";
            AfficherListe(_ctrl.RechercherClients(motCle));
        }
    }
}
