using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _service;

        public ClientsController(IClientService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.ObtenirTousClients());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try { return Ok(_service.ObtenirClientParId(id)); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("recherche")]
        public IActionResult Rechercher([FromQuery] string terme)
            => Ok(_service.RechercherClients(terme));

        [HttpPost]
        public IActionResult Create([FromBody] Client client)
        {
            try
            {
                _service.AjouterClient(client);
                return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
            }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Client client)
        {
            if (id != client.Id) return BadRequest(new { message = "ID incohérent." });
            try { _service.ModifierClient(client); return NoContent(); }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try { _service.SupprimerClient(id); return NoContent(); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }
    }
}
