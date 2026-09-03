import { NgClass, NgFor } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Paciente } from '../../models/paciente.models';
import { PacienteService } from '../../services/paciente.service';
import { Router } from '@angular/router';
import { FormComponent } from '../form/form.component';

@Component({
  selector: 'app-list',
  standalone: true,
  imports: [NgFor, NgClass, HttpClientModule, FormComponent, FormsModule],
  providers: [PacienteService ,HttpClient],
  templateUrl: './list.component.html',
  styleUrl: './list.component.css'
})
export class ListComponent {

  PacienteList: Paciente[] = [];
  editingPaciente: Paciente = {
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

  showModal = false;
  action: 'create' | 'update' = 'create';

  itemSelected: Paciente = {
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
  searchId: number | null = null;

  constructor(private pacienteservice: PacienteService, private router: Router){}

  ngOnInit(): void {
    this.loadPacientes();
  }

  loadPacientes(): void {
    this.pacienteservice.getPacientes('Obtener_Todos').subscribe((Pacientes: Paciente[]) => {
      this.PacienteList = Pacientes;
    });
  }

  searchPacienteById(): void {
    if (this.searchId && this.searchId > 0) {
      // Buscar paciente por ID
      this.pacienteservice.getPacienteById('Obtener_Por_Id', this.searchId).subscribe(
        (paciente: Paciente) => {
          // Si encuentra un paciente, mostrar solo ese en la lista
          this.PacienteList = [paciente];
        },
        (error) => {
          console.error('Error al buscar paciente:', error);
          // Si no encuentra, limpiar la lista o mostrar mensaje
          this.PacienteList = [];
          alert('No se encontró un paciente con el ID proporcionado');
        }
      );
    } else {
      // Si no hay ID, cargar todos los pacientes
      this.loadPacientes();
    }
  }

  onCreatePaciente(): void {
    this.showModal = true;
    this.action = 'create';
    this.itemSelected = {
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
  }

  onEditPaciente(paciente: Paciente): void {
    this.showModal = true;
    this.action = 'update';
    this.itemSelected = paciente ;
  }

  onCloseModal(action: boolean): void {
    this.showModal = !action;
    this.itemSelected = {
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
  }

  onDeletePaciente(id: number): void {
    if(confirm('¿Estas seguro de eliminar el paciente?')){
      this.pacienteservice.deletePaciente('Eliminar', id).subscribe(() => {
        this.PacienteList = this.PacienteList.filter(u => u.id !== id);
      }, error => {
        console.error('error al eliminar el paciente', error);
      });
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


