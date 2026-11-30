namespace GestionCommerciale.Core.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }
        public string NomEntreprise { get; set; } = string.Empty;
        public string NomResponsable { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public Fournisseur() { }

        public Fournisseur(int id, string nomEntreprise, string nomResponsable, string telephone, string email = "")
        {
            Id = id;
            NomEntreprise = nomEntreprise;
            NomResponsable = nomResponsable;
            Telephone = telephone;
            Email = email;
        }

        public override string ToString()
            => $"[{Id}] {NomEntreprise} | Responsable: {NomResponsable} | Tél: {Telephone}";
    }
}
