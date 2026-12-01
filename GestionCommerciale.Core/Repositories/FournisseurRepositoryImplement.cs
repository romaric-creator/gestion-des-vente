using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class FournisseurRepositoryImplement : IFournisseurRepository
    {
        private readonly List<Fournisseur> _fournisseurs = new();

        public void Ajouter(Fournisseur fournisseur) => _fournisseurs.Add(fournisseur);

        public void Modifier(Fournisseur fournisseur)
        {
            var index = _fournisseurs.FindIndex(f => f.Id == fournisseur.Id);
            if (index >= 0) _fournisseurs[index] = fournisseur;
        }

        public void Supprimer(int id) => _fournisseurs.RemoveAll(f => f.Id == id);

        public Fournisseur? ObtenirParId(int id) => _fournisseurs.FirstOrDefault(f => f.Id == id);

        public List<Fournisseur> ObtenirTous() => _fournisseurs.ToList();

        public List<Fournisseur> Rechercher(string motCle)
            => _fournisseurs.Where(f =>
                f.NomEntreprise.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                f.NomResponsable.Contains(motCle, StringComparison.OrdinalIgnoreCase)).ToList();

        public int ProchainId() => _fournisseurs.Count > 0 ? _fournisseurs.Max(f => f.Id) + 1 : 1;
    }
}
