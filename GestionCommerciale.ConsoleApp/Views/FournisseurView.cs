using GestionCommerciale.ConsoleApp.Controllers;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.ConsoleApp.Views
{
    public class FournisseurView
    {
        private readonly FournisseurController _ctrl;

        public FournisseurView(FournisseurController ctrl) => _ctrl = ctrl;

        public void AfficherMenu()
        {
            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== GESTION DES FOURNISSEURS ===");
                Console.ResetColor();
                Console.WriteLine("  1. Lister les fournisseurs");
                Console.WriteLine("  2. Ajouter un fournisseur");
                Console.WriteLine("  3. Supprimer un fournisseur");
                Console.WriteLine("  4. Rechercher un fournisseur");
                Console.WriteLine("  0. Retour");
                Console.Write("\nChoix : ");

                switch (Console.ReadLine())
                {
                    case "1": AfficherListe(_ctrl.ListerFournisseurs()); break;
                    case "2": SaisirAjouter(); break;
                    case "3": SaisirSupprimer(); break;
                    case "4": SaisirRecherche(); break;
                    case "0": continuer = false; break;
                }
            }
        }

        private void AfficherListe(List<Fournisseur> fournisseurs)
        {
            Console.WriteLine("\n--- Liste des fournisseurs ---");
            if (!fournisseurs.Any()) Console.WriteLine("Aucun fournisseur.");
            else fournisseurs.ForEach(f => Console.WriteLine(f));
            Console.ReadLine();
        }

        private void SaisirAjouter()
        {
            Console.Write("Nom entreprise : "); var nom = Console.ReadLine() ?? "";
            Console.Write("Nom responsable : "); var resp = Console.ReadLine() ?? "";
            Console.Write("Téléphone : "); var tel = Console.ReadLine() ?? "";
            Console.Write("Email : "); var email = Console.ReadLine() ?? "";
            _ctrl.AjouterFournisseur(nom, resp, tel, email);
            Console.ReadLine();
        }

        private void SaisirSupprimer()
        {
            Console.Write("ID : "); int.TryParse(Console.ReadLine(), out int id);
            _ctrl.SupprimerFournisseur(id);
            Console.ReadLine();
        }

        private void SaisirRecherche()
        {
            Console.Write("Mot-clé : "); var motCle = Console.ReadLine() ?? "";
            AfficherListe(_ctrl.RechercherFournisseurs(motCle));
        }
    }
}
