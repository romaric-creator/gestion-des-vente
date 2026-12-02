using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FournisseursController : ControllerBase
    {
        private readonly IFournisseurService _service;

        public FournisseursController(IFournisseurService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.ObtenirTousFournisseurs());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try { return Ok(_service.ObtenirFournisseurParId(id)); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("recherche")]
        public IActionResult Rechercher([FromQuery] string terme)
            => Ok(_service.RechercherFournisseurs(terme));

        [HttpPost]
        public IActionResult Create([FromBody] Fournisseur fournisseur)
        {
            try
            {
                _service.AjouterFournisseur(fournisseur);
                return CreatedAtAction(nameof(GetById), new { id = fournisseur.Id }, fournisseur);
            }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Fournisseur fournisseur)
        {
            if (id != fournisseur.Id) return BadRequest(new { message = "ID incohérent." });
            try { _service.ModifierFournisseur(fournisseur); return NoContent(); }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try { _service.SupprimerFournisseur(id); return NoContent(); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }
    }
}
