using _20251900146_YankelMartinez_WebApiPacientesExamen.Models;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Repositories;

namespace _20251900146_YankelMartinez_WebApiPacientesExamen.Services
{
    public class PacienteAppService
    {
        private readonly IPacienteRepository _repository;
        private readonly PacienteDomainService _domainService;

        public PacienteAppService(IPacienteRepository repository, PacienteDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<IEnumerable<Paciente>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Paciente?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Paciente> AddAsync(Paciente paciente)
        {
            _domainService.Validar(paciente);
            return await _repository.AddAsync(paciente);
        }

        public async Task<Paciente> UpdateAsync(Paciente paciente)
        {
            _domainService.Validar(paciente);
            return await _repository.UpdateAsync(paciente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}