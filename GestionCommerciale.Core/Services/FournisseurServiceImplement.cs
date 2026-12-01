using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;

namespace GestionCommerciale.Core.Services
{
    public class FournisseurServiceImplement : IFournisseurService
    {
        private readonly IFournisseurRepository _repo;

        public FournisseurServiceImplement(IFournisseurRepository repo) => _repo = repo;

        public void AjouterFournisseur(Fournisseur fournisseur)
        {
            if (string.IsNullOrWhiteSpace(fournisseur.NomEntreprise))
                throw new GestionCommercialeException("Le nom de l'entreprise est obligatoire.");
            fournisseur.Id = _repo.ProchainId();
            _repo.Ajouter(fournisseur);
        }

        public void ModifierFournisseur(Fournisseur fournisseur)
        {
            _ = _repo.ObtenirParId(fournisseur.Id) ?? throw new RessourceIntrouvableException("Fournisseur", fournisseur.Id);
            if (string.IsNullOrWhiteSpace(fournisseur.NomEntreprise))
                throw new GestionCommercialeException("Le nom de l'entreprise est obligatoire.");
            _repo.Modifier(fournisseur);
        }

        public void SupprimerFournisseur(int id)
        {
            _ = _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Fournisseur", id);
            _repo.Supprimer(id);
        }

        public Fournisseur ObtenirFournisseurParId(int id)
            => _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Fournisseur", id);

        public List<Fournisseur> ObtenirTousFournisseurs() => _repo.ObtenirTous();

        public List<Fournisseur> RechercherFournisseurs(string motCle) => _repo.Rechercher(motCle);
    }
}
