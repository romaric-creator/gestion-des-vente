
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class VenteRepositoryImplement : IVenteRepository
    {
        private readonly List<Vente> ventes = new List<Vente>();

        public void Ajouter(Vente vente)
        {
            if (vente.Id == 0)
            {
                vente.Id = ventes.Count == 0
                    ? 1
                    : ventes.Max(v => v.Id) + 1;
            }

            ventes.Add(vente);
        }

        public Vente? ObtenirParId(int id)
        {
            return ventes.FirstOrDefault(v => v.Id == id);
        }

        public List<Vente> ObtenirToutes()
        {
            return ventes.ToList();
        }
    }
}
