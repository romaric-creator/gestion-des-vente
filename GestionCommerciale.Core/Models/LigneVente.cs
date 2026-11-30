namespace GestionCommerciale.Core.Models
{
    public class LigneVente
    {
        public int Id { get; set; }
        public int ProduitId { get; set; }
        public string ProduitDesignation { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
        public decimal SousTotal => Quantite * PrixUnitaire;

        public LigneVente() { }

        public LigneVente(int id, int produitId, string produitDesignation, int quantite, decimal prixUnitaire)
        {
            Id = id;
            ProduitId = produitId;
            ProduitDesignation = produitDesignation;
            Quantite = quantite;
            PrixUnitaire = prixUnitaire;
        }

        public override string ToString()
            => $"  - {ProduitDesignation} x{Quantite} @ {PrixUnitaire:C} = {SousTotal:C}";
    }
}
