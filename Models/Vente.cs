
using System.Collections.Generic;
using System.Linq;
namespace GestionCommerciale.Core.Models

{
    public class Vente
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public DateTime DateVente { get; set; }

        public List<LigneVente> Lignes { get; set; }
            = new List<LigneVente>();

        public decimal MontantTotal
        {
            get
            {
                return Lignes.Sum(l => l.SousTotal);
            }
        }
    }
}
