using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Desafio_técnico_Back_End_Pleno_API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/aulas")]
    public class AulaController : ControllerBase
    {
        private readonly AulaService _service;

        public AulaController(AulaService context)
        {
            _service = context;
        }

        [HttpPost("post")]
        public IActionResult Post([FromBody] AulaDto aula)
        {
            var novaAula = _service.CadastroAula(aula);

            return CreatedAtAction(nameof(GetById), new { id = novaAula.Id }, novaAula);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var aula = _service.GetById(id);
            if (aula == null) return NotFound();
            return Ok(aula);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] AulaDto dto)
        {
            var (sucesso, mensagem, aula) = _service.AtualizarAula(id, dto);
            return Ok(new { message = mensagem, aula });
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var aula = _service.GetById(id);
            if (aula == null)
                return NotFound(new { message = "Aula não encontrado" });

            _service.Delete(aula);
            return NoContent();
        }

    }
}