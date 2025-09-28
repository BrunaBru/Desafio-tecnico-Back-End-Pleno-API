using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Enum;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/alunos")]
    public class AlunoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlunoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("post")]
        [Consumes("application/x-www-form-urlencoded", "multipart/form-data")]
        public IActionResult Post([FromForm] AlunoDto aluno)
        {
            var novoAluno = new Alunos
            {
                NomeAluno = aluno.NomeAluno,
                TipoPlano = aluno.TipoPlano,
                CapacidadeDeAulasDoPlano = aluno.TipoPlano switch
                {
                    TipoPlanoEnum.Mensal => 12,
                    TipoPlanoEnum.Trimestral => 20,
                    TipoPlanoEnum.Anual => 30,
                    _ => 0
                }
            };

            _context.Alunos.Add(novoAluno);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = novoAluno.Id }, novoAluno);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var aluno = _context.Alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null) return NotFound();

            return Ok(aluno);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] AlunoDto dto)
        {
            var aluno = _context.Alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound(new { message = "Aluno não encontrado" });

            aluno.NomeAluno = dto.NomeAluno;
            _context.SaveChanges();


            return Ok(aluno);
        }


        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var aluno = _context.Alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound(new { message = "Aluno não encontrado" });

            _context.Alunos.Remove(aluno);
            _context.SaveChanges();

            return NoContent();
        }


    }
}
