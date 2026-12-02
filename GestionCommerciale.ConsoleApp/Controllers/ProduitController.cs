using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;

namespace GestionCommerciale.ConsoleApp.Controllers
{
    public class ProduitController
    {
        private readonly IProduitService _service;

        public ProduitController(IProduitService service) => _service = service;

        public void AjouterProduit(string reference, string designation, decimal prix, int stock, int seuil = 5)
        {
            try
            {
                var produit = new Produit(0, reference, designation, prix, stock, seuil);
                _service.AjouterProduit(produit);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Produit '{designation}' ajouté avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public void ModifierProduit(int id, string reference, string designation, decimal prix, int stock, int seuil)
        {
            try
            {
                var produit = new Produit(id, reference, designation, prix, stock, seuil);
                _service.ModifierProduit(produit);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Produit modifié avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public void SupprimerProduit(int id)
        {
            try
            {
                _service.SupprimerProduit(id);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Produit supprimé avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public List<Produit> ListerProduits() => _service.ObtenirTousProduits();

        public List<Produit> RechercherProduits(string motCle) => _service.RechercherProduits(motCle);

        public void EntreeStock(int produitId, int quantite)
        {
            try
            {
                _service.EntreeStock(produitId, quantite);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Entrée stock de {quantite} unités enregistrée.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public List<Produit> ObtenirProduitsEnAlerte() => _service.ObtenirProduitsEnAlerte();
    }
}
