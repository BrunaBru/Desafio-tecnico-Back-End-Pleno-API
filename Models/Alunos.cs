using Desafio_técnico_Back_End_Pleno_API.Enum;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Desafio_técnico_Back_End_Pleno_API.Models
{
    public class Alunos
    {
        public int Id { get; set; }

        public required string NomeAluno { get; set; }
        
        public TipoPlanoEnum TipoPlano { get; set; }
        public int CapacidadeDeAulasDoPlano {  get; set; }
        public ICollection<Agendamentos> Agendamentos { get; set; } = new List<Agendamentos>();

    }
}
