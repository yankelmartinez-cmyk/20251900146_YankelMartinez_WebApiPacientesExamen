using _20251900146_YankelMartinez_WebApiPacientesExamen.Models;

namespace _20251900146_YankelMartinez_WebApiPacientesExamen.Repositories
{
    public interface IPacienteRepository
    {
        Task<IEnumerable<Paciente>> GetAllAsync();
        Task<Paciente?> GetByIdAsync(int id);
        Task<Paciente> AddAsync(Paciente paciente);
        Task<Paciente> UpdateAsync(Paciente paciente);
        Task<bool> DeleteAsync(int id);
    }
}