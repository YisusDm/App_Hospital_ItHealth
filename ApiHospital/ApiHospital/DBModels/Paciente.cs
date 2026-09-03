using System;
using System.Collections.Generic;

namespace ApiHospital.DBModels;

public partial class Paciente
{
    public int Id { get; set; }

    public int? TipoDocumento { get; set; }

    public int NumeroDocumento { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public string? CorreoElectronico { get; set; }

    public string Genero { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public int Activo { get; set; }
}
