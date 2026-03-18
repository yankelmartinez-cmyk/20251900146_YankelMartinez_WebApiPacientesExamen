using _20251900146_YankelMartinez_WebApiPacientesExamen.Models;

namespace _20251900146_YankelMartinez_WebApiPacientesExamen.Services
{
    public class PacienteDomainService
    {
        public void Validar(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                throw new Exception("El nombre completo no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad))
                throw new Exception("El número de identidad no puede estar vacío.");

            if (paciente.NumeroIdentidad.Length != 13)
                throw new Exception("El número de identidad debe tener exactamente 13 caracteres.");

            if (string.IsNullOrWhiteSpace(paciente.Telefono))
                throw new Exception("El teléfono no puede estar vacío.");

            if (paciente.Telefono.Length < 8)
                throw new Exception("El teléfono debe tener al menos 8 dígitos.");

            if (paciente.FechaNacimiento > DateTime.Now)
                throw new Exception("La fecha de nacimiento no puede ser mayor a la fecha actual.");
        }
    }
}