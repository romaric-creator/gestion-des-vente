
namespace GestionCommerciale.Core.Models
{
    public class Facture
    {
        public int Id { get; set; }

        public string Numero { get; set; } = "";

        public int VenteId { get; set; }

        public DateTime DateEmission { get; set; }

        public decimal MontantTotal { get; set; }
    }
}
