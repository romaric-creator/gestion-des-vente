using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IFactureRepository
    {
        void Ajouter(Facture facture);
        Facture? ObtenirParId(int id);
        Facture? ObtenirParVente(int venteId);
        List<Facture> ObtenirTous();
        int ProchainId();
        int ProchainNumeroSequence();
    }
}
