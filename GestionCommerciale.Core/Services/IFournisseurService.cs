using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IFournisseurService
    {
        void AjouterFournisseur(Fournisseur fournisseur);
        void ModifierFournisseur(Fournisseur fournisseur);
        void SupprimerFournisseur(int id);
        Fournisseur ObtenirFournisseurParId(int id);
        List<Fournisseur> ObtenirTousFournisseurs();
        List<Fournisseur> RechercherFournisseurs(string motCle);
    }
}
