
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class ClientRepositoryImplement : IClientRepository
    {
        private readonly List<Client> clients = new List<Client>();

        public void Ajouter(Client client)
        {
            if (client.Id == 0)
            {
                client.Id = clients.Count == 0
                    ? 1
                    : clients.Max(c => c.Id) + 1;
            }

            clients.Add(client);
        }

        public void Modifier(Client client)
        {
            int index = clients.FindIndex(c => c.Id == client.Id);

            if (index != -1)
            {
                clients[index] = client;
            }
        }

        public void Supprimer(int id)
        {
            Client? client = ObtenirParId(id);

            if (client != null)
            {
                clients.Remove(client);
            }
        }

        public Client? ObtenirParId(int id)
        {
            return clients.FirstOrDefault(c => c.Id == id);
        }

        public List<Client> ObtenirTous()
        {
            return clients.ToList();
        }
    }
}
