
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class ProduitRepositoryImplement : IProduitRepository
    {
        private readonly List<Produit> produits = new List<Produit>();

       
public void Ajouter(Produit produit)
{
    if (produit.Id == 0)
    {
        produit.Id = produits.Count == 0
            ? 1
            : produits.Max(p => p.Id) + 1;
    }

    produits.Add(produit);
}


        public void Modifier(Produit produit)
        {
            int index = produits.FindIndex(p => p.Id == produit.Id);

            if (index != -1)
            {
                produits[index] = produit;
            }
        }

        public void Supprimer(int id)
        {
            Produit? produit = ObtenirParId(id);

            if (produit != null)
            {
                produits.Remove(produit);
            }
        }

        public Produit? ObtenirParId(int id)
        {
            return produits.FirstOrDefault(p => p.Id == id);
        }

        public List<Produit> ObtenirTous()
        {
            return produits.ToList();
        }
    }
}
