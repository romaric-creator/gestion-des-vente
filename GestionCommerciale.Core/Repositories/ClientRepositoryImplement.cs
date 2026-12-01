using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class ClientRepositoryImplement : IClientRepository
    {
        private readonly List<Client> _clients = new();

        public void Ajouter(Client client) => _clients.Add(client);

        public void Modifier(Client client)
        {
            var index = _clients.FindIndex(c => c.Id == client.Id);
            if (index >= 0) _clients[index] = client;
        }

        public void Supprimer(int id) => _clients.RemoveAll(c => c.Id == id);

        public Client? ObtenirParId(int id) => _clients.FirstOrDefault(c => c.Id == id);

        public List<Client> ObtenirTous() => _clients.ToList();

        public List<Client> Rechercher(string motCle)
            => _clients.Where(c =>
                c.Nom.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                c.Telephone.Contains(motCle, StringComparison.OrdinalIgnoreCase)).ToList();

        public int ProchainId() => _clients.Count > 0 ? _clients.Max(c => c.Id) + 1 : 1;
    }
}
