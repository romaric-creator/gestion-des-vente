
namespace GestionCommerciale.Core.Models
{
    public class Produit
    {
        public int Id { get; set; }

        public string Reference { get; set; } = "";

        public string Designation { get; set; } = "";

        public decimal PrixUnitaire { get; set; }

        public int QuantiteStock { get; set; }

        public int SeuilAlerte { get; set; }
    }
}
