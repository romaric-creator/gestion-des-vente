
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Exceptions;

namespace GestionCommerciale.Core.Services
{
    public class ProduitServiceImplement : IProduitService
    {
        private readonly IProduitRepository repository;

        public ProduitServiceImplement(IProduitRepository repository)
        {
            this.repository = repository;
        }

        public void Ajouter(Produit produit)
        {
            ValiderProduit(produit);

            bool referenceExiste = repository.ObtenirTous()
                .Any(p => p.Reference == produit.Reference);

            if (referenceExiste)
            {
                throw new GestionCommercialeException(
                    "Cette référence existe déjà.");
            }

            repository.Ajouter(produit);
        }

        public void Modifier(Produit produit)
        {
            ValiderProduit(produit);

            Produit ancien = ObtenirParId(produit.Id);

            bool referenceExiste = repository.ObtenirTous()
                .Any(p => p.Reference == produit.Reference
                       && p.Id != produit.Id);

            if (referenceExiste)
            {
                throw new GestionCommercialeException(
                    "Cette référence est déjà utilisée.");
            }

            repository.Modifier(produit);
        }

        public void Supprimer(int id)
        {
            ObtenirParId(id);
            repository.Supprimer(id);
        }

        public Produit ObtenirParId(int id)
        {
            Produit? produit = repository.ObtenirParId(id);

            if (produit == null)
            {
                throw new RessourceIntrouvableException(
                    "Produit introuvable.");
            }

            return produit;
        }

        public List<Produit> ObtenirTous()
        {
            return repository.ObtenirTous();
        }

        public void EntreeStock(int id, int quantite)
        {
            if (quantite <= 0)
            {
                throw new GestionCommercialeException(
                    "La quantité doit être supérieure à zéro.");
            }

            Produit produit = ObtenirParId(id);

            produit.QuantiteStock += quantite;

            repository.Modifier(produit);
        }

        public void SortieStock(int id, int quantite)
        {
            if (quantite <= 0)
            {
                throw new GestionCommercialeException(
                    "La quantité doit être supérieure à zéro.");
            }

            Produit produit = ObtenirParId(id);

            if (produit.QuantiteStock < quantite)
            {
                throw new StockInsuffisantException(
                    "Stock insuffisant pour cette opération.");
            }

            produit.QuantiteStock -= quantite;

            repository.Modifier(produit);
        }

        public List<Produit> ProduitsEnAlerte()
        {
            return repository.ObtenirTous()
                .Where(p => p.QuantiteStock <= p.SeuilAlerte)
                .ToList();
        }

        private void ValiderProduit(Produit produit)
        {
            if (produit == null)
            {
                throw new GestionCommercialeException(
                    "Le produit est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(produit.Reference))
            {
                throw new GestionCommercialeException(
                    "La référence est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(produit.Designation))
            {
                throw new GestionCommercialeException(
                    "La désignation est obligatoire.");
            }

            if (produit.PrixUnitaire <= 0)
            {
                throw new GestionCommercialeException(
                    "Le prix doit être supérieur à zéro.");
            }

            if (produit.QuantiteStock < 0 ||
                produit.SeuilAlerte < 0)
            {
                throw new GestionCommercialeException(
                    "Les quantités ne peuvent pas être négatives.");
            }
        }
    }
}
