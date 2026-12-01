using GestionCommerciale.Core.Models;

namespace GestionCommerciale.Core.Services
{
    public interface IVenteService
    {
        Vente EnregistrerVente(int clientId, List<LigneVente> lignes);
        Vente ObtenirVenteParId(int id);
        List<Vente> ObtenirToutesVentes();
        List<Facture> ObtenirToutesFactures();
        Facture ObtenirFactureParVente(int venteId);
        decimal ObtenirChiffreAffairesTotal();
        List<(string Designation, int TotalVendu)> ObtenirProduitsPlusVendus(int top = 5);
    }
}
