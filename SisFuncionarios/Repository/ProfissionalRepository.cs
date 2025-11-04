using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SisFuncionarios.Data;
using SisFuncionarios.Model;
using Microsoft.EntityFrameworkCore;

namespace SisFuncionarios.Repository {
    public class ProfissionalRepository : IProfissionalRepository {
        private readonly ProfissionalContext _context;

        public ProfissionalRepository(ProfissionalContext context) {
            _context = context;
        }

        public async Task<List<Profissional>> ListarTodosAsync() {
            return await _context.Profissionais.ToListAsync();
        }

        public async Task<Profissional> BuscarPorIdAsync(int id) {
            return await _context.Profissionais.FindAsync(id);
        }

        public async Task AdicionarAsync(Profissional profissional) {
            await _context.Profissionais.AddAsync(profissional);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Profissional profissional) {
            var local = _context.Set<Profissional>()
                .Local
                .FirstOrDefault(entry => entry.Id == profissional.Id);

            if (local != null)
                _context.Entry(local).State = EntityState.Detached;

            _context.Entry(profissional).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(int id) {
            var profissional = await BuscarPorIdAsync(id);
            if (profissional != null) {
                _context.Profissionais.Remove(profissional);
                await _context.SaveChangesAsync();
            }
        }
    }
}
