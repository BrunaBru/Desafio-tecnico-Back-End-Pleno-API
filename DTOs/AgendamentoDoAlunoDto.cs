using System.Text.Json.Serialization;

namespace Desafio_técnico_Back_End_Pleno_API.DTOs
{
    public class AgendamentoDoAlunoDto
    {
        public int AlunoId { get; set; }
        public int AulaId { get; set; }
        public DateTime DataAgendamento { get; set; }
    }
}
