using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Enum;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Desafio_técnico_Back_End_Pleno_API.Service;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/alunos")]
    public class AlunoController : ControllerBase
    {
        private readonly AlunoService _service;

        public AlunoController(AlunoService context)
        {
            _service = context;
        }

        [HttpPost("post")]
        [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
        public IActionResult Post([FromForm] AlunoDto aluno)
        {            
            var novoAluno = _service.CadastroAluno(aluno);

            return CreatedAtAction(nameof(GetById), new { id = novoAluno.Id }, novoAluno);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var aluno = _service.GetById(id);

            if (aluno == null) return NotFound();

            return Ok(aluno);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] AlunoDto dto)
        {
            var (sucesso, mensagem, aluno) = _service.AtualizarAluno(id, dto);

            if (!sucesso)
                return NotFound(new { message = mensagem });

            return Ok(new { message = mensagem, aluno });
        }


        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var aluno = _service.GetById(id);

            if (aluno == null)
                return NotFound(new { message = "Aluno não encontrado" });

            _service.Delete(aluno);
            return NoContent();
        }


    }
}
