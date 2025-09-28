using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Desafio_técnico_Back_End_Pleno_API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/agendamentoDoAluno")]
    public class AgendamentoDoAlunoController : ControllerBase
    {
        private readonly AgendamentoDoAlunoService _service;

        public AgendamentoDoAlunoController(AgendamentoDoAlunoService service)
        {
            _service = service;
        }
        [HttpPost("post")]
        public IActionResult Post([FromBody] AgendamentoDoAlunoDto dto)
        {
            var (sucesso, erro, agendamento) = _service.Agendar(dto);

            if (!sucesso)
                return BadRequest(new { erro });

            return CreatedAtAction(nameof(GetById), new { id = agendamento!.Id }, agendamento);

        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var agendamento = _service.ObterPorId(id);
            if (agendamento == null)
                return NotFound();

            return Ok(agendamento);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.ObterTodos());
        }
    }
}
