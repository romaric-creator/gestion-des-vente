
namespace GestionCommerciale.Core.Exceptions
{
    public class StockInsuffisantException
        : GestionCommercialeException
    {
        public StockInsuffisantException(string message)
            : base(message)
        {
        }
    }
}
