using Desafio_técnico_Back_End_Pleno_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Desafio_técnico_Back_End_Pleno_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Alunos> Alunos { get; set; }
        public DbSet<Aulas> Aulas { get; set; }
        public DbSet<Agendamentos> Agendamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Agendamentos>()
                .HasOne(a => a.Aluno)
                .WithMany(al => al.Agendamentos)
                .HasForeignKey(a => a.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Agendamentos>()
                .HasOne(a => a.Aula)
                .WithMany(al => al.Agendamentos)
                .HasForeignKey(a => a.AulaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    
    }
}