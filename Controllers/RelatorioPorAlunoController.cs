using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Desafio_técnico_Back_End_Pleno_API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/RelatorioPorAlunos")]
    public class RelatorioPorAlunoController : ControllerBase
    {
        private readonly RelatorioPorAlunoService _service;
        private readonly AlunoService _alunoService;

        public RelatorioPorAlunoController(RelatorioPorAlunoService context, AlunoService alunoService )
        {
            _service = context;
            _alunoService = alunoService;
        }

        [HttpGet("aluno/{alunoId:int}")]
        public IActionResult GetRelatorioAluno(int alunoId)
        {
            var alunoExiste = _alunoService.GetById(alunoId);
            if (alunoExiste == null) 
                return NotFound();

            var relatorio = _service.GetRelatorioAluno(alunoId, alunoExiste);

            return Ok(relatorio);
        }
    }

}