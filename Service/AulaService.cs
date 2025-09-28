using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Models;

namespace Desafio_técnico_Back_End_Pleno_API.Service
{
    public class AulaService
    {
        private readonly AppDbContext _context;

        public AulaService(AppDbContext context)
        {
            _context = context;
        }

        public Aulas CadastroAula (AulaDto aula)
        {
            var novaAula = new Aulas
            {
                TipoAula = aula.TipoAula,
                DataHora = aula.DataHora,
                CapacidadeMaximaDeParticipantes = aula.CapacidadeMaximaDeParticipantes
            };
            _context.Aulas.Add(novaAula);
            _context.SaveChanges();
            return (novaAula);

        }

        public Aulas? GetById(int id) => _context.Aulas.FirstOrDefault(a => a.Id == id);

        public (bool sucesso, string mensagem, Aulas? aula) AtualizarAula(int id, AulaDto dto)
        {
            var aula = GetById(id);

            if (aula == null)
                return (false, "Aula não encontrado", null);

            aula.DataHora = dto.DataHora;
            aula.TipoAula = dto.TipoAula;
            aula.CapacidadeMaximaDeParticipantes = dto.CapacidadeMaximaDeParticipantes;
            _context.SaveChanges();

            return (true, "Aula atualizado com sucesso", aula);
        }

        public (bool sucesso, string mensagem) Delete(Aulas aula)
        {
            _context.Aulas.Remove(aula);
            _context.SaveChanges();
            return (true, "Aula removido com sucesso");

        }
    }
}
