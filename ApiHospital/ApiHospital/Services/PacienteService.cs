using ApiHospital.DBModels;
using ApiHospital.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace ApiHospital.Services
{
    public class PacienteService : IPacienteService
    {
        private readonly string _connectionString;

        public PacienteService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("cadenaSQL");
        }

        public async Task<Paciente> CreatePacienteAsync(Paciente paciente)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                var command = new SqlCommand("SP_AddPaciente", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TipoDocumento", paciente.TipoDocumento.HasValue ? paciente.TipoDocumento.Value : (object)DBNull.Value);
                command.Parameters.AddWithValue("@NumeroDocumento", paciente.NumeroDocumento);
                command.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                command.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento);
                command.Parameters.AddWithValue("@CorreoElectronico", string.IsNullOrEmpty(paciente.CorreoElectronico) ? (object)DBNull.Value : paciente.CorreoElectronico);
                command.Parameters.AddWithValue("@Genero", paciente.Genero);
                command.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(paciente.Direccion) ? (object)DBNull.Value : paciente.Direccion);
                command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(paciente.Telefono) ? (object)DBNull.Value : paciente.Telefono);
                command.Parameters.AddWithValue("@Activo", paciente.Activo);

                await command.ExecuteNonQueryAsync();

                // Obtener el ID del último registro insertado
                var getIdCommand = new SqlCommand("SELECT SCOPE_IDENTITY()", connection);
                var result = await getIdCommand.ExecuteScalarAsync();
                if (result != null && result != DBNull.Value)
                {
                    paciente.Id = Convert.ToInt32(result);
                }

                return paciente;
            }
        }

        public async Task<bool> DeletePacienteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SP_DeletePaciente", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                var rowsAffected = await command.ExecuteNonQueryAsync();

                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<Paciente>> GetAllPacientesAsync()
        {
            var pacientes = new List<Paciente>();
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SP_GetPaciente", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        pacientes.Add(new Paciente
                        {
                            Id = reader.GetInt32(0),
                            TipoDocumento = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                            NumeroDocumento = reader.GetInt32(2),
                            Nombre = reader.GetString(3),
                            FechaNacimiento = reader.GetDateTime(4),
                            CorreoElectronico = reader.IsDBNull(5) ? null : reader.GetString(5),
                            Genero = reader.GetString(6),
                            Direccion = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Telefono = reader.IsDBNull(8) ? null : reader.GetString(8),
                            Activo = reader.GetInt32(9)
                        });
                    }
                }
            }
            return pacientes;
        }

        public async Task<Paciente> GetPacienteByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SP_GetByIdPaciente", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Paciente
                        {
                            Id = reader.GetInt32(0),
                            TipoDocumento = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                            NumeroDocumento = reader.GetInt32(2),
                            Nombre = reader.GetString(3),
                            FechaNacimiento = reader.GetDateTime(4),
                            CorreoElectronico = reader.IsDBNull(5) ? null : reader.GetString(5),
                            Genero = reader.GetString(6),
                            Direccion = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Telefono = reader.IsDBNull(8) ? null : reader.GetString(8),
                            Activo = reader.GetInt32(9)
                        };
                    }
                }
            }
            return null;
        }

        public async Task<Paciente> UpdatePacienteAsync(Paciente paciente)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                var command = new SqlCommand("SP_UpdatePaciente", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Id", paciente.Id);
                command.Parameters.AddWithValue("@TipoDocumento", paciente.TipoDocumento.HasValue ? paciente.TipoDocumento.Value : (object)DBNull.Value);
                command.Parameters.AddWithValue("@NumeroDocumento", paciente.NumeroDocumento);
                command.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                command.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento);
                command.Parameters.AddWithValue("@CorreoElectronico", string.IsNullOrEmpty(paciente.CorreoElectronico) ? (object)DBNull.Value : paciente.CorreoElectronico);
                command.Parameters.AddWithValue("@Genero", paciente.Genero);
                command.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(paciente.Direccion) ? (object)DBNull.Value : paciente.Direccion);
                command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(paciente.Telefono) ? (object)DBNull.Value : paciente.Telefono);
                command.Parameters.AddWithValue("@Activo", paciente.Activo);

                await command.ExecuteNonQueryAsync();

                return paciente;
            }
        }
    }
}
