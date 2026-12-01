using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class FactureRepositoryImplement : IFactureRepository
    {
        private readonly List<Facture> _factures = new();

        public void Ajouter(Facture facture) => _factures.Add(facture);

        public Facture? ObtenirParId(int id) => _factures.FirstOrDefault(f => f.Id == id);

        public Facture? ObtenirParVente(int venteId) => _factures.FirstOrDefault(f => f.VenteId == venteId);

        public List<Facture> ObtenirTous() => _factures.ToList();

        public int ProchainId() => _factures.Count > 0 ? _factures.Max(f => f.Id) + 1 : 1;

        public int ProchainNumeroSequence() => _factures.Count + 1;
    }
}
