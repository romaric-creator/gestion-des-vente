using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;

namespace GestionCommerciale.ConsoleApp.Controllers
{
    public class ClientController
    {
        private readonly IClientService _service;

        public ClientController(IClientService service) => _service = service;

        public void AjouterClient(string nom, string telephone, string email = "", string adresse = "")
        {
            try
            {
                var client = new Client(0, nom, telephone, email, adresse);
                _service.AjouterClient(client);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Client '{nom}' ajouté avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public void ModifierClient(int id, string nom, string telephone, string email, string adresse)
        {
            try
            {
                _service.ModifierClient(new Client(id, nom, telephone, email, adresse));
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Client modifié avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public void SupprimerClient(int id)
        {
            try
            {
                _service.SupprimerClient(id);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Client supprimé avec succès.");
            }
            catch (GestionCommercialeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            finally { Console.ResetColor(); }
        }

        public List<Client> ListerClients() => _service.ObtenirTousClients();
        public List<Client> RechercherClients(string motCle) => _service.RechercherClients(motCle);
    }
}
