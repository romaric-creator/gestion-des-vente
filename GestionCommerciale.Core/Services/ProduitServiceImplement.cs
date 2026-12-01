using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;

namespace GestionCommerciale.Core.Services
{
    public class ProduitServiceImplement : IProduitService
    {
        private readonly IProduitRepository _repo;

        public ProduitServiceImplement(IProduitRepository repo) => _repo = repo;

        public void AjouterProduit(Produit produit)
        {
            if (produit.PrixUnitaire <= 0)
                throw new GestionCommercialeException("Le prix unitaire doit être strictement positif.");
            if (produit.QuantiteStock < 0)
                throw new GestionCommercialeException("La quantité en stock ne peut pas être négative.");
            if (_repo.ObtenirParReference(produit.Reference) != null)
                throw new GestionCommercialeException($"Un produit avec la référence '{produit.Reference}' existe déjà.");

            produit.Id = _repo.ProchainId();
            _repo.Ajouter(produit);
        }

        public void ModifierProduit(Produit produit)
        {
            var existant = _repo.ObtenirParId(produit.Id)
                ?? throw new RessourceIntrouvableException("Produit", produit.Id);
            if (produit.PrixUnitaire <= 0)
                throw new GestionCommercialeException("Le prix unitaire doit être strictement positif.");
            var doublon = _repo.ObtenirParReference(produit.Reference);
            if (doublon != null && doublon.Id != produit.Id)
                throw new GestionCommercialeException($"La référence '{produit.Reference}' est déjà utilisée.");
            _repo.Modifier(produit);
        }

        public void SupprimerProduit(int id)
        {
            _ = _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Produit", id);
            _repo.Supprimer(id);
        }

        public Produit ObtenirProduitParId(int id)
            => _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Produit", id);

        public List<Produit> ObtenirTousProduits() => _repo.ObtenirTous();

        public List<Produit> RechercherProduits(string motCle) => _repo.Rechercher(motCle);

        public void EntreeStock(int produitId, int quantite)
        {
            if (quantite <= 0) throw new GestionCommercialeException("La quantité d'entrée doit être positive.");
            var produit = ObtenirProduitParId(produitId);
            produit.QuantiteStock += quantite;
            _repo.Modifier(produit);
        }

        public void SortieStock(int produitId, int quantite)
        {
            if (quantite <= 0) throw new GestionCommercialeException("La quantité de sortie doit être positive.");
            var produit = ObtenirProduitParId(produitId);
            if (produit.QuantiteStock < quantite)
                throw new StockInsuffisantException(produit.Reference, produit.QuantiteStock, quantite);
            produit.QuantiteStock -= quantite;
            _repo.Modifier(produit);
        }

        public List<Produit> ObtenirProduitsEnAlerte()
            => _repo.ObtenirTous().Where(p => p.QuantiteStock <= p.SeuilAlerte).ToList();

        public List<string> ObtenirDesignationsTries()
            => _repo.ObtenirTous().OrderBy(p => p.Designation).Select(p => p.Designation).ToList();
    }
}
