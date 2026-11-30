namespace GestionCommerciale.Core.Exceptions
{
    public class RessourceIntrouvableException : GestionCommercialeException
    {
        public string TypeRessource { get; }
        public object Identifiant { get; }

        public RessourceIntrouvableException(string typeRessource, object identifiant)
            : base($"{typeRessource} avec l'identifiant '{identifiant}' est introuvable.")
        {
            TypeRessource = typeRessource;
            Identifiant = identifiant;
        }
    }
}
