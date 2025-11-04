using System.Collections.Generic;
using System.Threading.Tasks; 
using SisFuncionarios.Model;

namespace SisFuncionarios.Service {
    public interface IProfissionalService {

        Task<List<Profissional>> ListarTodosAsync();
        Task<Profissional> BuscarPorIdAsync(int id);
        Task SalvarAsync(Profissional profissional);
        Task DeletarAsync(int id);

        decimal CalcularHoraExtra(Profissional profissional, int horasExtras);
    }
}
