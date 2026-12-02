using GestionCommerciale.Core.Exceptions;
using GestionCommerciale.Core.Models;
using GestionCommerciale.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommerciale.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentesController : ControllerBase
    {
        private readonly IVenteService _service;

        public VentesController(IVenteService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.ObtenirToutesVentes());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try { return Ok(_service.ObtenirVenteParId(id)); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPost]
        public IActionResult Create([FromBody] NouvelleVenteDto dto)
        {
            try
            {
                var vente = _service.EnregistrerVente(dto.ClientId, dto.Lignes);
                return CreatedAtAction(nameof(GetById), new { id = vente.Id }, vente);
            }
            catch (GestionCommercialeException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("factures")]
        public IActionResult GetFactures() => Ok(_service.ObtenirToutesFactures());

        [HttpGet("{id}/facture")]
        public IActionResult GetFacture(int id)
        {
            try { return Ok(_service.ObtenirFactureParVente(id)); }
            catch (RessourceIntrouvableException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("statistiques")]
        public IActionResult GetStatistiques()
        {
            return Ok(new
            {
                ChiffreAffairesTotal = _service.ObtenirChiffreAffairesTotal(),
                NombreVentes = _service.ObtenirToutesVentes().Count,
                ProduitsPlusVendus = _service.ObtenirProduitsPlusVendus(5)
                    .Select(x => new { Designation = x.Item1, TotalVendu = x.Item2 })
            });
        }
    }

    public record NouvelleVenteDto(int ClientId, List<LigneVente> Lignes);
}
