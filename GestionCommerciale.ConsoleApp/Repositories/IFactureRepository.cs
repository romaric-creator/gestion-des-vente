
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Repositories
{
    public interface IFactureRepository
    {
        void Ajouter(Facture facture);

        Facture? ObtenirParId(int id);

        Facture? ObtenirParVenteId(int venteId);

        List<Facture> ObtenirToutes();
    }
}
