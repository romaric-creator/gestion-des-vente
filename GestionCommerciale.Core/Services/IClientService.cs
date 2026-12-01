using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IClientService
    {
        void AjouterClient(Client client);
        void ModifierClient(Client client);
        void SupprimerClient(int id);
        Client ObtenirClientParId(int id);
        List<Client> ObtenirTousClients();
        List<Client> RechercherClients(string motCle);
    }
}
