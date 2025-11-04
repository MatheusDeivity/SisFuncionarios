using Microsoft.EntityFrameworkCore;
using SisFuncionarios.Model;

namespace SisFuncionarios.Data {
    public class ProfissionalContext : DbContext {
        public ProfissionalContext(DbContextOptions<ProfissionalContext> options) : base(options) {
        }

        public DbSet<Profissional> Profissionais { get; set; }
    }
}
