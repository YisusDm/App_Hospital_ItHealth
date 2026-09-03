using ApiHospital.DBModels;


namespace ApiHospital.Interfaces
{
    public interface IPacienteService
    {
        Task<IEnumerable<Paciente>> GetAllPacientesAsync();
        Task<Paciente> GetPacienteByIdAsync(int id);
        Task<Paciente> CreatePacienteAsync(Paciente paciente);
        Task<Paciente> UpdatePacienteAsync(Paciente paciente);
        Task<bool> DeletePacienteAsync(int id);
    }
}
