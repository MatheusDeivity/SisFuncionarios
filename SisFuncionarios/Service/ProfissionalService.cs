using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SisFuncionarios.Model;
using SisFuncionarios.Repository;

namespace SisFuncionarios.Service {
    public class ProfissionalService : IProfissionalService {
        private readonly IProfissionalRepository _repository;

        public ProfissionalService(IProfissionalRepository repository) {
            _repository = repository;
        }

        public async Task SalvarAsync(Profissional profissional) {
            if (string.IsNullOrWhiteSpace(profissional.NomeCompleto))
                throw new ArgumentException("O nome completo é obrigatório.");

            if (string.IsNullOrWhiteSpace(profissional.RG))
                throw new ArgumentException("O RG é obrigatório.");

            if (string.IsNullOrWhiteSpace(profissional.Endereco))
                throw new ArgumentException("O endereço é obrigatório.");

            if (string.IsNullOrWhiteSpace(profissional.Telefone))
                throw new ArgumentException("O telefone é obrigatório.");

            if (profissional.Salario < 0)
                throw new ArgumentException("O salário não pode ser negativo.");

            if (profissional.Id == 0)
                await _repository.AdicionarAsync(profissional);
            else
                await _repository.AtualizarAsync(profissional);
        }

        public async Task<List<Profissional>> ListarTodosAsync() {
            return await _repository.ListarTodosAsync();
        }

        public async Task<Profissional> BuscarPorIdAsync(int id) {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task DeletarAsync(int id) {
            await _repository.DeletarAsync(id);
        }

        public decimal CalcularHoraExtra(Profissional profissional, int horasExtras) {
            if (profissional == null || horasExtras <= 0)
                return profissional?.Salario ?? 0;

            decimal adicional = profissional.Salario * 0.05m * horasExtras;
            return profissional.Salario + adicional;
        }
    }
}
