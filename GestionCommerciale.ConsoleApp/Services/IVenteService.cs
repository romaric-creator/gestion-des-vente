
using System.Collections.Generic;
using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IVenteService
    {
        Vente EnregistrerVente(
            int clientId,
            List<LigneVente> lignes);

        Vente ObtenirParId(int id);

        List<Vente> ObtenirToutes();

        decimal CalculerChiffreAffaires();

        int NombreTotalVentes();
    }
}
