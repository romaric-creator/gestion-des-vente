using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class ProduitRepositoryImplement : IProduitRepository
    {
        private readonly List<Produit> _produits = new();

        public void Ajouter(Produit produit) => _produits.Add(produit);

        public void Modifier(Produit produit)
        {
            var index = _produits.FindIndex(p => p.Id == produit.Id);
            if (index >= 0) _produits[index] = produit;
        }

        public void Supprimer(int id) => _produits.RemoveAll(p => p.Id == id);

        public Produit? ObtenirParId(int id) => _produits.FirstOrDefault(p => p.Id == id);

        public Produit? ObtenirParReference(string reference)
            => _produits.FirstOrDefault(p => p.Reference == reference);

        public List<Produit> ObtenirTous() => _produits.ToList();

        public List<Produit> Rechercher(string motCle)
            => _produits.Where(p =>
                p.Reference.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                p.Designation.Contains(motCle, StringComparison.OrdinalIgnoreCase)).ToList();

        public int ProchainId() => _produits.Count > 0 ? _produits.Max(p => p.Id) + 1 : 1;
    }
}
