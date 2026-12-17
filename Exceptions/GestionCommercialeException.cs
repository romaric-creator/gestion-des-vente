
using System;

namespace GestionCommerciale.Core.Exceptions
{
    public class GestionCommercialeException : Exception
    {
        public GestionCommercialeException(string message)
            : base(message)
        {
        }
    }
}