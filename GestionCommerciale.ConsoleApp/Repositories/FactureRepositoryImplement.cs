
using System.Collections.Generic;
using System.Linq;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public class FactureRepositoryImplement : IFactureRepository
    {
        private readonly List<Facture> factures =
            new List<Facture>();

        public void Ajouter(Facture facture)
        {
            if (facture.Id == 0)
            {
                facture.Id = factures.Count == 0
                    ? 1
                    : factures.Max(f => f.Id) + 1;
            }

            factures.Add(facture);
        }

        public Facture? ObtenirParId(int id)
        {
            return factures.FirstOrDefault(f => f.Id == id);
        }

        public Facture? ObtenirParVenteId(int venteId)
        {
            return factures.FirstOrDefault(
                f => f.VenteId == venteId);
        }

        public List<Facture> ObtenirToutes()
        {
            return factures.ToList();
        }
    }
}
