
using System;
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Exceptions;

namespace GestionCommerciale.Core.Services
{
    public class FournisseurServiceImplement : IFournisseurService
    {
        private readonly IFournisseurRepository repository;

        public FournisseurServiceImplement(
            IFournisseurRepository repository)
        {
            this.repository = repository;
        }

        public void Ajouter(Fournisseur fournisseur)
        {
            ValiderFournisseur(fournisseur);

            repository.Ajouter(fournisseur);
        }

        public void Modifier(Fournisseur fournisseur)
        {
            ValiderFournisseur(fournisseur);

            ObtenirParId(fournisseur.Id);

            repository.Modifier(fournisseur);
        }

        public void Supprimer(int id)
        {
            ObtenirParId(id);

            repository.Supprimer(id);
        }

        public Fournisseur ObtenirParId(int id)
        {
            Fournisseur? fournisseur = repository.ObtenirParId(id);

            if (fournisseur == null)
            {
                throw new RessourceIntrouvableException(
                    "Fournisseur introuvable.");
            }

            return fournisseur;
        }

        public List<Fournisseur> ObtenirTous()
        {
            return repository.ObtenirTous();
        }

        public List<Fournisseur> Rechercher(string nom)
        {
            return repository.ObtenirTous()
                .Where(f => f.NomEntreprise.Contains(
                    nom, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Fournisseur> TrierParNom()
        {
            return repository.ObtenirTous()
                .OrderBy(f => f.NomEntreprise)
                .ToList();
        }

        private void ValiderFournisseur(Fournisseur fournisseur)
        {
            if (fournisseur == null)
            {
                throw new GestionCommercialeException(
                    "Le fournisseur est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(fournisseur.NomEntreprise))
            {
                throw new GestionCommercialeException(
                    "Le nom de l'entreprise est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(fournisseur.Telephone))
            {
                throw new GestionCommercialeException(
                    "Le téléphone du fournisseur est obligatoire.");
            }
        }
    }
}
