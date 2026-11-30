namespace GestionCommerciale.Core.Exceptions
{
    public class StockInsuffisantException : GestionCommercialeException
    {
        public string ProduitReference { get; }
        public int StockDisponible { get; }
        public int QuantiteDemandee { get; }

        public StockInsuffisantException(string produitReference, int stockDisponible, int quantiteDemandee)
            : base($"Stock insuffisant pour le produit '{produitReference}'. Disponible: {stockDisponible}, Demandé: {quantiteDemandee}.")
        {
            ProduitReference = produitReference;
            StockDisponible = stockDisponible;
            QuantiteDemandee = quantiteDemandee;
        }
    }
}
