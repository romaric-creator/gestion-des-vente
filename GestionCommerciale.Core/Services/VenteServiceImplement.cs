using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Repositories;

namespace GestionCommerciale.Core.Services
{
    public class VenteServiceImplement : IVenteService
    {
        private readonly IVenteRepository _venteRepo;
        private readonly IFactureRepository _factureRepo;
        private readonly IClientRepository _clientRepo;
        private readonly IProduitRepository _produitRepo;

        public VenteServiceImplement(
            IVenteRepository venteRepo,
            IFactureRepository factureRepo,
            IClientRepository clientRepo,
            IProduitRepository produitRepo)
        {
            _venteRepo = venteRepo;
            _factureRepo = factureRepo;
            _clientRepo = clientRepo;
            _produitRepo = produitRepo;
        }

        public Vente EnregistrerVente(int clientId, List<LigneVente> lignes)
        {
            var client = _clientRepo.ObtenirParId(clientId)
                ?? throw new RessourceIntrouvableException("Client", clientId);

            foreach (var ligne in lignes)
            {
                var produit = _produitRepo.ObtenirParId(ligne.ProduitId)
                    ?? throw new RessourceIntrouvableException("Produit", ligne.ProduitId);
                if (produit.QuantiteStock < ligne.Quantite)
                    throw new StockInsuffisantException(produit.Reference, produit.QuantiteStock, ligne.Quantite);
                ligne.ProduitDesignation = produit.Designation;
                ligne.PrixUnitaire = produit.PrixUnitaire;
            }

            foreach (var ligne in lignes)
            {
                var produit = _produitRepo.ObtenirParId(ligne.ProduitId)!;
                produit.QuantiteStock -= ligne.Quantite;
                _produitRepo.Modifier(produit);
                ligne.Id = lignes.IndexOf(ligne) + 1;
            }

            var vente = new Vente(_venteRepo.ProchainId(), clientId, client.Nom) { Lignes = lignes };
            _venteRepo.Ajouter(vente);

            var sequence = _factureRepo.ProchainNumeroSequence();
            var facture = new Facture(
                _factureRepo.ProchainId(),
                $"FAC-{DateTime.Now.Year}-{sequence:D3}",
                vente.Id, clientId, client.Nom, vente.MontantTotal);
            _factureRepo.Ajouter(facture);

            return vente;
        }

        public Vente ObtenirVenteParId(int id)
            => _venteRepo.ObtenirParId(id) ?? throw new RessourceIntrouvableException("Vente", id);

        public List<Vente> ObtenirToutesVentes() => _venteRepo.ObtenirTous();

        public List<Facture> ObtenirToutesFactures() => _factureRepo.ObtenirTous();

        public Facture ObtenirFactureParVente(int venteId)
            => _factureRepo.ObtenirParVente(venteId) ?? throw new RessourceIntrouvableException("Facture pour vente", venteId);

        public decimal ObtenirChiffreAffairesTotal()
            => _venteRepo.ObtenirTous().Sum(v => v.MontantTotal);

        public List<(string Designation, int TotalVendu)> ObtenirProduitsPlusVendus(int top = 5)
            => _venteRepo.ObtenirTous()
                .SelectMany(v => v.Lignes)
                .GroupBy(l => l.ProduitDesignation)
                .Select(g => (Designation: g.Key, TotalVendu: g.Sum(l => l.Quantite)))
                .OrderByDescending(x => x.TotalVendu)
                .Take(top)
                .ToList();
    }
}
