namespace Desafio_técnico_Back_End_Pleno_API.Models
{
    public class Agendamentos
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Alunos Aluno { get; set; }

        public int AulaId { get; set; }
        public Aulas Aula { get; set; }
        public DateTime DataAgendamento { get; set; }

    }
}
