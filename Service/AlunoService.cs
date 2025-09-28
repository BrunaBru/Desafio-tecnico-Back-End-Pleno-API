using Desafio_técnico_Back_End_Pleno_API.Data;
using Desafio_técnico_Back_End_Pleno_API.DTOs;
using Desafio_técnico_Back_End_Pleno_API.Enum;
using Desafio_técnico_Back_End_Pleno_API.Models;

namespace Desafio_técnico_Back_End_Pleno_API.Service
{
    public class AlunoService
    {
        private readonly AppDbContext _context;

        public AlunoService(AppDbContext context)
        {
            _context = context;
        }

        public Alunos CadastroAluno(AlunoDto aluno)
        {
            var novoAluno = new Alunos
            {
                NomeAluno = aluno.NomeAluno,
                TipoPlano = aluno.TipoPlano,
                CapacidadeDeAulasDoPlano = aluno.TipoPlano switch
                {
                    TipoPlanoEnum.Mensal => 12,
                    TipoPlanoEnum.Trimestral => 20,
                    TipoPlanoEnum.Anual => 30,
                    _ => 0
                }
            };

            _context.Alunos.Add(novoAluno);
            _context.SaveChanges();
            return (novoAluno);

        }

        public Alunos? GetById(int id) => _context.Alunos.FirstOrDefault(a => a.Id == id);

        public (bool sucesso, string mensagem, Alunos? aluno) AtualizarAluno(int id, AlunoDto dto)
        {
            var aluno = GetById(id);

            if (aluno == null)
                return (false, "Aluno não encontrado", null);

            aluno.NomeAluno = dto.NomeAluno;

            _context.SaveChanges();

            return (true, "Aluno atualizado com sucesso", aluno);
        }

        public (bool sucesso, string mensagem) Delete (Alunos aluno)
        {
            _context.Alunos.Remove(aluno);
            _context.SaveChanges();
            return (true, "Aluno removido com sucesso");

        }
    }
}
