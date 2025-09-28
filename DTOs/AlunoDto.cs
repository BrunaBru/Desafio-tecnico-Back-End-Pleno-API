using Desafio_técnico_Back_End_Pleno_API.Enum;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Desafio_técnico_Back_End_Pleno_API.DTOs
{
    public class AlunoDto
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        public required string NomeAluno { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo de plano é obrigatório")]

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TipoPlanoEnum TipoPlano { get; set; }
    }
}
