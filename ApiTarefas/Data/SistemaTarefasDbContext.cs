using ApiTarefas.Data.Map;
using ApiTarefas.Model;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Data
{
    public class SistemaTarefasDbContext : DbContext
    {
        public SistemaTarefasDbContext(DbContextOptions<SistemaTarefasDbContext> options)
    : base(options)
        {
        }

        public DbSet<TarefaModel> Tarefas { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<LoginModel> Logins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new TarefaMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
