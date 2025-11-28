using DiversityApi.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DiversityApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<LogAuditoriaDiversidade> LogsAuditoria { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Departamento>(entity =>
            {
                entity.ToTable("DIV_DEPARTAMENTOS");
                entity.HasKey(d => d.IdDepto);

                entity.Property(d => d.IdDepto)
                      .HasColumnName("ID_DEPTO");

                entity.Property(d => d.NomeDepto)
                      .HasColumnName("NOME_DEPTO")
                      .IsRequired()
                      .HasMaxLength(100);
            });

            
            modelBuilder.Entity<Funcionario>(entity =>
            {
                entity.ToTable("DIV_FUNCIONARIOS");
                entity.HasKey(f => f.IdFunc);

                entity.Property(f => f.IdFunc)
                      .HasColumnName("ID_FUNC");

                entity.Property(f => f.NomeCompleto)
                      .HasColumnName("NOME_COMPLETO")
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(f => f.Cargo)
                      .HasColumnName("CARGO")
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(f => f.Genero)
                      .HasColumnName("GENERO")
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(f => f.Etnia)
                      .HasColumnName("ETNIA")
                      .IsRequired()
                      .HasMaxLength(50);

                
                entity.Property(f => f.Pcd)
                      .HasColumnName("PCD")
                      .HasConversion(
                          v => v ? "S" : "N",
                          v => v == "S")
                      .IsRequired();

                entity.Property(f => f.IdDepto)
                      .HasColumnName("ID_DEPTO");

                entity.HasOne(f => f.Departamento)
                      .WithMany(d => d.Funcionarios)
                      .HasForeignKey(f => f.IdDepto)
                      .HasConstraintName("FK_DEPTO");
            });

            
            modelBuilder.Entity<LogAuditoriaDiversidade>(entity =>
            {
                entity.ToTable("DIV_LOG_AUDITORIA_DIVERSIDADE");
                entity.HasKey(l => l.IdLog);

                entity.Property(l => l.IdLog)
                      .HasColumnName("ID_LOG");

                entity.Property(l => l.Evento)
                      .HasColumnName("EVENTO")
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(l => l.Descricao)
                      .HasColumnName("DESCRICAO")
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(l => l.DataHora)
                      .HasColumnName("DATA_HORA");

                entity.Property(l => l.UsuarioDb)
                      .HasColumnName("USUARIO_DB")
                      .HasMaxLength(30);
            });
        }
    }
}
