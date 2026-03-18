using Microsoft.AspNetCore.Mvc;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Models;
using _20251900146_YankelMartinez_WebApiPacientesExamen.Services;

namespace _20251900146_YankelMartinez_WebApiPacientesExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteAppService _appService;

        public PacientesController(PacienteAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pacientes = await _appService.GetAllAsync();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var paciente = await _appService.GetByIdAsync(id);
            if (paciente == null) return NotFound();
            return Ok(paciente);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Paciente paciente)
        {
            try
            {
                var nuevo = await _appService.AddAsync(paciente);
                return Ok(nuevo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Paciente paciente)
        {
            try
            {
                paciente.Id = id;
                var actualizado = await _appService.UpdateAsync(paciente);
                return Ok(actualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _appService.DeleteAsync(id);
            if (!resultado) return NotFound();
            return Ok("Paciente inactivado correctamente.");
        }
    }
}