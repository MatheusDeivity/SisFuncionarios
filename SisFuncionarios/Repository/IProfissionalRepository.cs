using System.Collections.Generic;
using System.Threading.Tasks;
using SisFuncionarios.Model;

namespace SisFuncionarios.Repository {
    public interface IProfissionalRepository {
        Task<List<Profissional>> ListarTodosAsync();
        Task<Profissional> BuscarPorIdAsync(int id);
        Task AdicionarAsync(Profissional profissional);
        Task AtualizarAsync(Profissional profissional);
        Task DeletarAsync(int id);
    }
}
