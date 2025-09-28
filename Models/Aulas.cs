using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Desafio_técnico_Back_End_Pleno_API.Models
{
    public class Aulas
    {
        public int Id { get; set; }

        public string TipoAula { get; set; }

        public DateTime DataHora { get; set; }
        public int CapacidadeMaximaDeParticipantes { get; set; }
        public ICollection<Agendamentos> Agendamentos { get; set; } = new List<Agendamentos>();
    }
}
