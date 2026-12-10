
using System;
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;
using GestionCommerciale.Core.Exceptions;

namespace GestionCommerciale.Core.Services
{
    public class VenteServiceImplement : IVenteService
    {
        private readonly IVenteRepository venteRepository;
        private readonly IFactureRepository factureRepository;
        private readonly IClientService clientService;
        private readonly IProduitService produitService;

        public VenteServiceImplement(
            IVenteRepository venteRepository,
            IFactureRepository factureRepository,
            IClientService clientService,
            IProduitService produitService)
        {
            this.venteRepository = venteRepository;
            this.factureRepository = factureRepository;
            this.clientService = clientService;
            this.produitService = produitService;
        }

        public Vente EnregistrerVente(
            int clientId,
            List<LigneVente> lignes)
        {
            // 1. Vérifier le client
            clientService.ObtenirParId(clientId);

            // 2. Vérifier les lignes de vente
            if (lignes == null || lignes.Count == 0)
            {
                throw new GestionCommercialeException(
                    "La vente doit contenir au moins un produit.");
            }

            // 3. Regrouper les produits identiques
            var groupes = lignes.GroupBy(l => l.ProduitId);

            // 4. Vérifier tous les produits et les stocks
            foreach (var groupe in groupes)
            {
                if (groupe.Any(l => l.Quantite <= 0))
                {
                    throw new GestionCommercialeException(
                        "La quantité doit être supérieure à zéro.");
                }

                int quantiteTotale = groupe.Sum(l => l.Quantite);

                Produit produit =
                    produitService.ObtenirParId(groupe.Key);

                if (produit.QuantiteStock < quantiteTotale)
                {
                    throw new StockInsuffisantException(
                        "Stock insuffisant pour : "
                        + produit.Designation);
                }
            }

            // 5. Construire les lignes avec les prix actuels
            List<LigneVente> nouvellesLignes =
                new List<LigneVente>();

            foreach (var groupe in lignes.GroupBy(l => l.ProduitId))
            {
                Produit produit =
                    produitService.ObtenirParId(groupe.Key);

                int quantiteTotale = groupe.Sum(l => l.Quantite);

                nouvellesLignes.Add(new LigneVente
                {
                    ProduitId = produit.Id,
                    Quantite = quantiteTotale,
                    PrixUnitaire = produit.PrixUnitaire
                });
            }

            // 6. Créer la vente
            Vente vente = new Vente
            {
                ClientId = clientId,
                DateVente = DateTime.Now,
                Lignes = nouvellesLignes
            };

            // 7. Déduire les quantités du stock
            foreach (LigneVente ligne in nouvellesLignes)
            {
                produitService.SortieStock(
                    ligne.ProduitId,
                    ligne.Quantite);
            }

            // 8. Enregistrer la vente
            venteRepository.Ajouter(vente);

            // 9. Générer la facture
            Facture facture = new Facture
            {
                Numero = "FAC-" +
                    DateTime.Now.ToString("yyyyMMdd-HHmmss")
                    + "-" + vente.Id,

                VenteId = vente.Id,
                DateEmission = DateTime.Now,
                MontantTotal = vente.MontantTotal
            };

            factureRepository.Ajouter(facture);

            return vente;
        }

        public Vente ObtenirParId(int id)
        {
            Vente? vente = venteRepository.ObtenirParId(id);

            if (vente == null)
            {
                throw new RessourceIntrouvableException(
                    "Vente introuvable.");
            }

            return vente;
        }

        public List<Vente> ObtenirToutes()
        {
            return venteRepository.ObtenirToutes();
        }

        public decimal CalculerChiffreAffaires()
        {
            return venteRepository.ObtenirToutes()
                .Sum(v => v.MontantTotal);
        }

        public int NombreTotalVentes()
        {
            return venteRepository.ObtenirToutes().Count;
        }
    }
}
