
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IClientService
    {
        void Ajouter(Client client);

        void Modifier(Client client);

        void Supprimer(int id);

        Client ObtenirParId(int id);

        List<Client> ObtenirTous();

        List<Client> Rechercher(string nom);

        List<Client> TrierParNom();
    }
}
