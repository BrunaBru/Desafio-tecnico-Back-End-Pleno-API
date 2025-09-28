using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/aulas")]
    public class AulaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AulaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("post")]
        public IActionResult Post([FromBody] AulaDto aula)
        {
            var novaAula = new Aulas
            {
                TipoAula = aula.TipoAula,
                DataHora = aula.DataHora,
                CapacidadeMaximaDeParticipantes = aula.CapacidadeMaximaDeParticipantes
            };
            _context.Aulas.Add(novaAula);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = novaAula.Id }, novaAula);

        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var aula = _context.Aulas.FirstOrDefault(a => a.Id == id);
            if (aula == null) return NotFound();
            return Ok(aula);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] AulaDto dto)
        {
            var aula = _context.Aulas.FirstOrDefault(a => a.Id == id);
            if (aula == null)
                return NotFound(new { message = "Aula não encontrado" });
            aula.DataHora = dto.DataHora;

            aula.TipoAula = dto.TipoAula;
            aula.CapacidadeMaximaDeParticipantes = dto.CapacidadeMaximaDeParticipantes;
            _context.SaveChanges();

            return Ok(aula);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var aula = _context.Aulas.FirstOrDefault(a => a.Id == id);
            if (aula == null)
                return NotFound(new { message = "Aula não encontrado" });

            _context.Aulas.Remove(aula);
            return NoContent();
        }

    }
}