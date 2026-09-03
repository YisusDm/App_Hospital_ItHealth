import { Component, Input, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { PacienteService } from '../../services/paciente.service';
import { Paciente } from '../../models/paciente.models';

@Component({
  selector: 'app-form',
  standalone: true,
  imports: [FormsModule, HttpClientModule],
  providers: [PacienteService, HttpClient],
  templateUrl: './form.component.html',
  styleUrl: './form.component.css'
})
export class FormComponent {
  @Output() pacienteSaved = new EventEmitter<Paciente>();
  @Output() close = new EventEmitter<boolean>();

  @Input() itemSelected: Paciente = {
    id: 0,
    tipoDocumento: null,
    numeroDocumento: 0,
    nombre: '',
    fechaNacimiento: new Date(),
    correoElectronico: null,
    genero: '',
    direccion: null,
    telefono: null,
    activo: 1
  };

  constructor(private pacienteservice: PacienteService) { }

  onSubmit(): void {
    if (!this.itemSelected) return;

    //Creacion
    if (this.itemSelected.id === 0) {
      this.pacienteservice.createPaciente('Crear', this.itemSelected).subscribe({
        next: response => {
          alert('Paciente creado correctamente')
          this.pacienteSaved.emit(this.itemSelected);
          this.close.emit(true);
        },
        error: error => alert('Error al crear el paciente')
        });

      } else {
        this.pacienteservice.updatePaciente('Actualizar', this.itemSelected).subscribe({
          next: response => {
            alert('Paciente Editado correctamente')
            this.pacienteSaved.emit(this.itemSelected);
            this.close.emit(true);
            },
          error: error => alert('Error al Editar el paciente')
          });
        }

      }

      closeModal(e: any): void {
        e.preventDefault();
        this.close.emit(true);
      }

      getDateString(date: Date): string {
        if (!date) return '';
        const d = new Date(date);
        const year = d.getFullYear();
        const month = String(d.getMonth() + 1).padStart(2, '0');
        const day = String(d.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
      }

      get fechaNacimientoString(): string {
        return this.getDateString(this.itemSelected.fechaNacimiento);
      }

      set fechaNacimientoString(value: string) {
        if (value) {
          this.itemSelected.fechaNacimiento = new Date(value);
        }
      }

      getTipoDocumentoNombre(tipoDocumento: number | null): string {
        if (!tipoDocumento) return '-';
        const tipos: { [key: number]: string } = {
          1: 'Cédula Ciudadanía',
          2: 'Cédula Extranjera',
          3: 'Tarjeta Identidad',
          4: 'Pasaporte',
          5: 'NIT',
          6: 'Registro Civil',
          7: 'Permiso Especial de Permanencia'
        };
        return tipos[tipoDocumento] || '-';
      }
}
