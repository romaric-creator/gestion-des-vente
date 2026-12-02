using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;

namespace GestionCommerciale.ConsoleApp.Controllers
{
    public class FournisseurController
    {
        private readonly IFournisseurService _service;

        public FournisseurController(IFournisseurService service) => _service = service;

        public void AjouterFournisseur(string nomEntreprise, string nomResponsable, string telephone, string email = "")
        {
            try
            {
                var f = new Fournisseur(0, nomEntreprise, nomResponsable, telephone, email);
                _service.AjouterFournisseur(f);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Fournisseur '{nomEntreprise}' ajouté avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public void SupprimerFournisseur(int id)
        {
            try
            {
                _service.SupprimerFournisseur(id);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Fournisseur supprimé.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public List<Fournisseur> ListerFournisseurs() => _service.ObtenirTousFournisseurs();
        public List<Fournisseur> RechercherFournisseurs(string motCle) => _service.RechercherFournisseurs(motCle);
    }
}
