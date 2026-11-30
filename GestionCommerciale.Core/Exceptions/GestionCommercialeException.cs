namespace GestionCommerciale.Core.Exceptions
{
    public class GestionCommercialeException : Exception
    {
        public GestionCommercialeException(string message) : base(message) { }
        public GestionCommercialeException(string message, Exception innerException) : base(message, innerException) { }
    }
}
