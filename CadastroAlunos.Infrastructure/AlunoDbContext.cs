using CadastroAlunos.Domain;
using Microsoft.EntityFrameworkCore;

namespace CadastroAlunos.Infrastructure
{
    // O DbContext é a classe do EF Core responsável por gerenciar a conexão e o mapeamento
    public class AlunoDbContext : DbContext
    {
        // DbSet representa a tabela de alunos no banco de dados
        public DbSet<Aluno> Alunos { get; set; }

        // Método chamado pelo EF Core para configurar a conexão com o banco
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Configuração da connection string (usando SQL Server local como exemplo didático)
                // Em um ambiente de produção, isso viria de um arquivo de configuração ou variável de ambiente.
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CadastroAlunosDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}