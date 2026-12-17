
namespace GestionCommerciale.Core.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }

        public string NomEntreprise { get; set; } = "";

        public string NomResponsable { get; set; } = "";

        public string Telephone { get; set; } = "";

        public string Email { get; set; } = "";

        public string Adresse { get; set; } = "";
    }
}
