using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IProduitService
    {
        void AjouterProduit(Produit produit);
        void ModifierProduit(Produit produit);
        void SupprimerProduit(int id);
        Produit ObtenirProduitParId(int id);
        List<Produit> ObtenirTousProduits();
        List<Produit> RechercherProduits(string motCle);
        void EntreeStock(int produitId, int quantite);
        void SortieStock(int produitId, int quantite);
        List<Produit> ObtenirProduitsEnAlerte();
        List<string> ObtenirDesignationsTries();
    }
}
