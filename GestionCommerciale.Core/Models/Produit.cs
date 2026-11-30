namespace GestionCommerciale.Core.Models
{
    public class Produit
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int QuantiteStock { get; set; }
        public int SeuilAlerte { get; set; } = 5;

        public Produit() { }

        public Produit(int id, string reference, string designation, decimal prixUnitaire, int quantiteStock, int seuilAlerte = 5)
        {
            Id = id;
            Reference = reference;
            Designation = designation;
            PrixUnitaire = prixUnitaire;
            QuantiteStock = quantiteStock;
            SeuilAlerte = seuilAlerte;
        }

        public override string ToString()
            => $"[{Id}] {Reference} - {Designation} | Prix: {PrixUnitaire:C} | Stock: {QuantiteStock} | Seuil: {SeuilAlerte}";
    }
}
