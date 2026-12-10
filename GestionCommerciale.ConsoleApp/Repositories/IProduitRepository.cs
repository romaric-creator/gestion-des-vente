
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IProduitRepository
    {
        void Ajouter(Produit produit);

        void Modifier(Produit produit);

        void Supprimer(int id);

        Produit? ObtenirParId(int id);

        List<Produit> ObtenirTous();
    }
}
