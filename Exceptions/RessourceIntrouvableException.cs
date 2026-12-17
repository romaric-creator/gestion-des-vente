
namespace GestionCommerciale.Core.Exceptions
{
    public class RessourceIntrouvableException
        : GestionCommercialeException
    {
        public RessourceIntrouvableException(string message)
            : base(message)
        {
        }
    }
}
