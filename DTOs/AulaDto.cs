using Desafio_técnico_Back_End_Pleno_API.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Desafio_técnico_Back_End_Pleno_API.DTOs
{
    public class AulaDto
    {
        [Required]
        public required string TipoAula { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DataHora { get; set; }
        [Required]
        public int CapacidadeMaximaDeParticipantes { get; set; }
    }
}
