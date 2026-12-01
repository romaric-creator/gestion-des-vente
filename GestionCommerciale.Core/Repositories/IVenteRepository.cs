using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IVenteRepository
    {
        void Ajouter(Vente vente);
        Vente? ObtenirParId(int id);
        List<Vente> ObtenirTous();
        List<Vente> ObtenirParClient(int clientId);
        int ProchainId();
    }
}
