using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProduitsController : ControllerBase
    {
        private readonly IProduitService _service;

        public ProduitsController(IProduitService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.ObtenirTousProduits());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try { return Ok(_service.ObtenirProduitParId(id)); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("recherche")]
        public IActionResult Rechercher([FromQuery] string terme)
            => Ok(_service.RechercherProduits(terme));

        [HttpGet("alertes")]
        public IActionResult GetAlertes() => Ok(_service.ObtenirProduitsEnAlerte());

        [HttpPost]
        public IActionResult Create([FromBody] Produit produit)
        {
            try
            {
                _service.AjouterProduit(produit);
                return CreatedAtAction(nameof(GetById), new { id = produit.Id }, produit);
            }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Produit produit)
        {
            if (id != produit.Id) return BadRequest(new { message = "ID incohérent." });
            try { _service.ModifierProduit(produit); return NoContent(); }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try { _service.SupprimerProduit(id); return NoContent(); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPost("{id}/entree-stock")]
        public IActionResult EntreeStock(int id, [FromBody] int quantite)
        {
            try { _service.EntreeStock(id, quantite); return Ok(new { message = "Stock mis à jour." }); }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
