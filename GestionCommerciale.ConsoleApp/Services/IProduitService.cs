
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IProduitService
    {
        void Ajouter(Produit produit);

        void Modifier(Produit produit);

        void Supprimer(int id);

        Produit ObtenirParId(int id);

        List<Produit> ObtenirTous();

        void EntreeStock(int id, int quantite);

        void SortieStock(int id, int quantite);

        List<Produit> ProduitsEnAlerte();
    }
}
