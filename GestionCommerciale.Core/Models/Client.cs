namespace GestionCommerciale.Core.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;

        public Client() { }

        public Client(int id, string nom, string telephone, string email = "", string adresse = "")
        {
            Id = id;
            Nom = nom;
            Telephone = telephone;
            Email = email;
            Adresse = adresse;
        }

        public override string ToString()
            => $"[{Id}] {Nom} | Tél: {Telephone} | Email: {Email}";
    }
}
