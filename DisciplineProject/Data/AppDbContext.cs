using DisciplineProject.Models;
using Microsoft.EntityFrameworkCore;

namespace DisciplineProject.Data
{
    public class AppDbContext : DbContext
    {
        // Configuração inicial do DbContext informando as opções e informações
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
               
        }

        // Criando as tabelas
        public DbSet<UserModel> Users { get; set; }
        public DbSet<TaskModel> Tasks { get; set; }

    }
}
