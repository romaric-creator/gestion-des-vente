
namespace GestionCommerciale.Core.Models
{
    public class LigneVente
    {
        public int Id { get; set; }

        public int ProduitId { get; set; }

        public int Quantite { get; set; }

        public decimal PrixUnitaire { get; set; }

        public decimal SousTotal
        {
            get { return Quantite * PrixUnitaire; }
        }
    }
}
