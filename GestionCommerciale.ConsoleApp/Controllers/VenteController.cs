using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;

namespace GestionCommerciale.ConsoleApp.Controllers
{
    public class VenteController
    {
        private readonly IVenteService _service;

        public VenteController(IVenteService service) => _service = service;

        public void EnregistrerVente(int clientId, List<LigneVente> lignes)
        {
            try
            {
                var vente = _service.EnregistrerVente(clientId, lignes);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Vente #{vente.Id} enregistrée. Total: {vente.MontantTotal:C}");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public List<Vente> ListerVentes() => _service.ObtenirToutesVentes();
        public List<Facture> ListerFactures() => _service.ObtenirToutesFactures();
        public decimal ChiffreAffaires() => _service.ObtenirChiffreAffairesTotal();
        public List<(string, int)> ProduitsPlusVendus(int top = 5) => _service.ObtenirProduitsPlusVendus(top);
    }
}
