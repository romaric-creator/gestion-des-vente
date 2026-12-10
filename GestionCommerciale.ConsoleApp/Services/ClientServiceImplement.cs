
using System;
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Exceptions;

namespace GestionCommerciale.Core.Services
{
    public class ClientServiceImplement : IClientService
    {
        private readonly IClientRepository repository;

        public ClientServiceImplement(IClientRepository repository)
        {
            this.repository = repository;
        }

        public void Ajouter(Client client)
        {
            ValiderClient(client);

            repository.Ajouter(client);
        }

        public void Modifier(Client client)
        {
            ValiderClient(client);

            ObtenirParId(client.Id);

            repository.Modifier(client);
        }

        public void Supprimer(int id)
        {
            ObtenirParId(id);

            repository.Supprimer(id);
        }

        public Client ObtenirParId(int id)
        {
            Client? client = repository.ObtenirParId(id);

            if (client == null)
            {
                throw new RessourceIntrouvableException(
                    "Client introuvable.");
            }

            return client;
        }

        public List<Client> ObtenirTous()
        {
            return repository.ObtenirTous();
        }

        public List<Client> Rechercher(string nom)
        {
            return repository.ObtenirTous()
                .Where(c => c.Nom.Contains(
                    nom, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Client> TrierParNom()
        {
            return repository.ObtenirTous()
                .OrderBy(c => c.Nom)
                .ToList();
        }

        private void ValiderClient(Client client)
        {
            if (client == null)
            {
                throw new GestionCommercialeException(
                    "Le client est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(client.Nom))
            {
                throw new GestionCommercialeException(
                    "Le nom du client est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(client.Telephone))
            {
                throw new GestionCommercialeException(
                    "Le téléphone du client est obligatoire.");
            }
        }
    }
}
