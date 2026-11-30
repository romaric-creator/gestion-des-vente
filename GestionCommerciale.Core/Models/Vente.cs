namespace GestionCommerciale.Core.Models
{
    public class Vente
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientNom { get; set; } = string.Empty;
        public DateTime DateVente { get; set; }
        public List<LigneVente> Lignes { get; set; } = new();
        public decimal MontantTotal => Lignes.Sum(l => l.SousTotal);

        public Vente() { }

        public Vente(int id, int clientId, string clientNom)
        {
            Id = id;
            ClientId = clientId;
            ClientNom = clientNom;
            DateVente = DateTime.Now;
        }

        public override string ToString()
            => $"[{Id}] Vente du {DateVente:dd/MM/yyyy} - Client: {ClientNom} | Total: {MontantTotal:C}";
    }
}
