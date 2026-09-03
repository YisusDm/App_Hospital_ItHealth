export interface Paciente {
  id: number;
  tipoDocumento: number | null;
  numeroDocumento: number;
  nombre: string;
  fechaNacimiento: Date;
  correoElectronico: string | null;
  genero: string;
  direccion: string | null;
  telefono: string | null;
  activo: number;
}

