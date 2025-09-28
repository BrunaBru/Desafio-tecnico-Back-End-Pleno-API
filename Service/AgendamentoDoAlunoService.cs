using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;

namespace Desafio_técnico_Back_End_Pleno_API.Service
{
    public class AgendamentoDoAlunoService
    {
        private readonly AppDbContext _context;

        public AgendamentoDoAlunoService(AppDbContext context)
        {
            _context = context;
        }
        public (bool Sucesso, string? Erro, Agendamentos? Entidade) Agendar(AgendamentoDoAlunoDto dto)
        {
            var aluno = _context.Alunos.FirstOrDefault(a => a.Id == dto.AlunoId);
            if (aluno is null)
                return (false, $"Aluno {dto.AlunoId} não encontrado.", null);

            var aula = _context.Aulas.FirstOrDefault(a => a.Id == dto.AulaId);
            if (aula is null)
                return (false, $"Aula {dto.AulaId} não encontrada.", null);

            var qtdAgendadosNaAula = _context.Agendamentos.Count(a => a.AulaId == dto.AulaId);
            if (qtdAgendadosNaAula >= aula.CapacidadeMaximaDeParticipantes)
                return (false, "A aula já está lotada.", null);

            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            var agendamentosAlunoNoMes = _context.Agendamentos
                .Where(a => a.AlunoId == dto.AlunoId && a.DataAgendamento >= inicioMes && a.DataAgendamento <= fimMes)
                .Count();

            if (agendamentosAlunoNoMes >= aluno.CapacidadeDeAulasDoPlano)
                return (false, $"O aluno já atingiu o limite do plano ({aluno.CapacidadeDeAulasDoPlano} aulas no mês).", null);

            var novoAgendamento = new Agendamentos
            {
                AlunoId = aluno.Id,
                AulaId = aula.Id,
                DataAgendamento = dto.DataAgendamento
            };

            _context.Agendamentos.Add(novoAgendamento);
            _context.SaveChanges();

            return (true, null, novoAgendamento);
        }
        public Agendamentos? ObterPorId(int id) => _context.Agendamentos.FirstOrDefault(a => a.Id == id);
        public IEnumerable<Agendamentos> ObterTodos() => _context.Agendamentos.ToList();

    }
}
