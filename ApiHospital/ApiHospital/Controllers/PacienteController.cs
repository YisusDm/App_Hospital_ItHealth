using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiHospital.DBModels;
using ApiHospital.Interfaces;

namespace ApiHospital.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        private readonly IPacienteService _pacienteService;

        public PacienteController(IPacienteService pacienteService)
        {
            _pacienteService = pacienteService;
        }


        //Get All Paciente
        [HttpGet("Obtener_Todos")]
        public async Task<ActionResult<IEnumerable<Paciente>>> GetAllPacientes()
        {
            try
            {
                var pacientes = await _pacienteService.GetAllPacientesAsync();
                return Ok(pacientes);
            }
            catch (Exception ex) 
            { 
              return StatusCode(500, new {message = "Error al Obtener los pacientes", error =  ex.Message});  
            }
        }



        //Get Paciente by Id
        [HttpGet("Obtener_Por_Id/{id}")]
        public async Task<ActionResult<Paciente>> GetPacienteById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "El ID debe ser mayor a cero" });
                }

                var paciente = await _pacienteService.GetPacienteByIdAsync(id);
                if (paciente == null)
                {
                    return NotFound(new { message = $"No se encontró el paciente con ID {id}" });
                }
                return Ok(paciente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener el paciente", error = ex.Message });
            }
        }

        //Create Paciente
        [HttpPost("Crear")]
        public async Task<ActionResult<Paciente>> CreatePaciente([FromBody] Paciente paciente)
        {
            try
            {
                if (paciente == null)
                {
                    return BadRequest(new { message = "El paciente no puede ser nulo" });
                }

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(paciente.Nombre))
                {
                    return BadRequest(new { message = "El nombre es requerido" });
                }

                if (paciente.NumeroDocumento <= 0)
                {
                    return BadRequest(new { message = "El número de documento debe ser mayor a cero" });
                }

                if (string.IsNullOrWhiteSpace(paciente.Genero))
                {
                    return BadRequest(new { message = "El género es requerido" });
                }

                var nuevoPaciente = await _pacienteService.CreatePacienteAsync(paciente);
                return CreatedAtAction(nameof(GetPacienteById), new { id = nuevoPaciente.Id }, nuevoPaciente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el paciente", error = ex.Message });
            }
        }

        //Update Paciente
        [HttpPut("Actualizar/{id}")]
        public async Task<ActionResult<Paciente>> UpdatePaciente(int id, [FromBody] Paciente paciente)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "El ID debe ser mayor a cero" });
                }

                if (paciente == null)
                {
                    return BadRequest(new { message = "El paciente no puede ser nulo" });
                }

                if (id != paciente.Id)
                {
                    return BadRequest(new { message = "El ID de la URL no coincide con el ID del paciente" });
                }

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(paciente.Nombre))
                {
                    return BadRequest(new { message = "El nombre es requerido" });
                }

                if (paciente.NumeroDocumento <= 0)
                {
                    return BadRequest(new { message = "El número de documento debe ser mayor a cero" });
                }

                if (string.IsNullOrWhiteSpace(paciente.Genero))
                {
                    return BadRequest(new { message = "El género es requerido" });
                }

                var pacienteExistente = await _pacienteService.GetPacienteByIdAsync(id);
                if (pacienteExistente == null)
                {
                    return NotFound(new { message = $"No se encontró el paciente con ID {id}" });
                }

                var pacienteActualizado = await _pacienteService.UpdatePacienteAsync(paciente);
                return Ok(pacienteActualizado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el paciente", error = ex.Message });
            }
        }

        //Delete Paciente
        [HttpDelete("Eliminar/{id}")]
        public async Task<ActionResult> DeletePaciente(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "El ID debe ser mayor a cero" });
                }

                var pacienteExistente = await _pacienteService.GetPacienteByIdAsync(id);
                if (pacienteExistente == null)
                {
                    return NotFound(new { message = $"No se encontró el paciente con ID {id}" });
                }

                var eliminado = await _pacienteService.DeletePacienteAsync(id);
                if (!eliminado)
                {
                    return StatusCode(500, new { message = "Error al eliminar el paciente" });
                }

                return Ok(new { message = $"Paciente con ID {id} eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el paciente", error = ex.Message });
            }
        }

    }
}
