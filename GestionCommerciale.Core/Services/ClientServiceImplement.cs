using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;

namespace GestionCommerciale.Core.Services
{
    public class ClientServiceImplement : IClientService
    {
        private readonly IClientRepository _repo;

        public ClientServiceImplement(IClientRepository repo) => _repo = repo;

        public void AjouterClient(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.Nom))
                throw new GestionCommercialeException("Le nom du client est obligatoire.");
            if (string.IsNullOrWhiteSpace(client.Telephone))
                throw new GestionCommercialeException("Le téléphone du client est obligatoire.");
            client.Id = _repo.ProchainId();
            _repo.Ajouter(client);
        }

        public void ModifierClient(Client client)
        {
            _ = _repo.ObtenirParId(client.Id) ?? throw new RessourceIntrouvableException("Client", client.Id);
            if (string.IsNullOrWhiteSpace(client.Nom))
                throw new GestionCommercialeException("Le nom du client est obligatoire.");
            if (string.IsNullOrWhiteSpace(client.Telephone))
                throw new GestionCommercialeException("Le téléphone du client est obligatoire.");
            _repo.Modifier(client);
        }

        public void SupprimerClient(int id)
        {
            _ = _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Client", id);
            _repo.Supprimer(id);
        }

        public Client ObtenirClientParId(int id)
            => _repo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Client", id);

        public List<Client> ObtenirTousClients() => _repo.ObtenirTous();

        public List<Client> RechercherClients(string motCle)
            => _repo.Rechercher(motCle);
    }
}
