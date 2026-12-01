using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class VenteRepositoryImplement : IVenteRepository
    {
        private readonly List<Vente> _ventes = new();

        public void Ajouter(Vente vente) => _ventes.Add(vente);

        public Vente? ObtenirParId(int id) => _ventes.FirstOrDefault(v => v.Id == id);

        public List<Vente> ObtenirTous() => _ventes.ToList();

        public List<Vente> ObtenirParClient(int clientId)
            => _ventes.Where(v => v.ClientId == clientId).ToList();

        public int ProchainId() => _ventes.Count > 0 ? _ventes.Max(v => v.Id) + 1 : 1;
    }
}
