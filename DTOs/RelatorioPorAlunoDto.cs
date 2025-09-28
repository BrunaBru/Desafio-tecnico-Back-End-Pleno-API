namespace Desafio_técnico_Back_End_Pleno_API.DTOs
{
    public class RelatorioPorAlunoDto
    {
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; }
        public int TotalAgendamentosNoMes { get; set; }
        public List<string> TiposDeAulaMaisFrequentes { get; set; }

    }
}