namespace GestionCommerciale.Core.Models
{
    public class Facture
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int VenteId { get; set; }
        public int ClientId { get; set; }
        public string ClientNom { get; set; } = string.Empty;
        public DateTime DateFacture { get; set; }
        public decimal MontantTotal { get; set; }

        public Facture() { }

        public Facture(int id, string numero, int venteId, int clientId, string clientNom, decimal montantTotal)
        {
            Id = id;
            Numero = numero;
            VenteId = venteId;
            ClientId = clientId;
            ClientNom = clientNom;
            MontantTotal = montantTotal;
            DateFacture = DateTime.Now;
        }

        public override string ToString()
            => $"[{Numero}] Facture du {DateFacture:dd/MM/yyyy} - Client: {ClientNom} | Montant: {MontantTotal:C}";
    }
}
