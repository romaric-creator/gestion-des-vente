using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IFournisseurRepository
    {
        void Ajouter(Fournisseur fournisseur);
        void Modifier(Fournisseur fournisseur);
        void Supprimer(int id);
        Fournisseur? ObtenirParId(int id);
        List<Fournisseur> ObtenirTous();
        List<Fournisseur> Rechercher(string motCle);
        int ProchainId();
    }
}
