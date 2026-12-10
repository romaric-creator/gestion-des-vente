
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IClientRepository
    {
        void Ajouter(Client client);

        void Modifier(Client client);

        void Supprimer(int id);

        Client? ObtenirParId(int id);

        List<Client> ObtenirTous();
    }
}
