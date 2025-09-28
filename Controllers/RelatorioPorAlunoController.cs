using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Desafio_técnico_Back_End_Pleno_API.Controllers
{
    [ApiController]
    [Route("api/RelatorioPorAlunos")]
    public class RelatorioPorAlunoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RelatorioPorAlunoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("aluno/{alunoId:int}")]
        public IActionResult GetRelatorioAluno(int alunoId)
        {
            var aluno = _context.Alunos.FirstOrDefault(a => a.Id == alunoId);
            if (aluno == null)
                return NotFound($"Aluno {alunoId} não encontrado.");

            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            var agendamentosNoMes = _context.Agendamentos
                .Where(a => a.AlunoId == alunoId && a.DataAgendamento >= inicioMes && a.DataAgendamento <= fimMes)
                .ToList();

            var totalAgendamentos = agendamentosNoMes.Count;

            var tiposDeAula = agendamentosNoMes
                .Join(_context.Aulas, ag => ag.AulaId, aula => aula.Id, (ag, aula) => aula.TipoAula)
                .GroupBy(tipo => tipo)
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Key} ({g.Count()}x)")
                .ToList();

            var relatorio = new RelatorioPorAlunoDto
            {
                AlunoId = aluno.Id,
                NomeAluno = aluno.NomeAluno,
                TotalAgendamentosNoMes = totalAgendamentos,
                TiposDeAulaMaisFrequentes = tiposDeAula
            };

            return Ok(relatorio);
        }
    }

}