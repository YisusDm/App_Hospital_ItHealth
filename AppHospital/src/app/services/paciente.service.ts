import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Paciente } from '../models/paciente.models';

@Injectable({
  providedIn: 'root'
})
export class PacienteService {
  private baseUrl = 'https://localhost:7092/api/Paciente'; //URL base de la Api

  constructor(private http: HttpClient) { }

  //Configuracion de encabezados
  private getHeaders(): HttpHeaders{
    return new HttpHeaders({
      'Content-Type': 'application/json',
      'Accept': 'application/json',
    });
  }

  //Metodo Get para obtener pacientes
  getPacientes(endpoint: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${endpoint}`, { headers: this.getHeaders() });
  }

  //Metodo Get para obtener paciente por ID
  getPacienteById(endpoint: string, id: number): Observable<any> {
    const url = `${this.baseUrl}/${endpoint}/${id}`;
    return this.http.get(url, { headers: this.getHeaders() });
  }

  //Metodo para crear un nuevo paciente
  createPaciente(endpoint: string, paciente: Paciente): Observable<any> {
    return this.http.post(`${this.baseUrl}/${endpoint}`, paciente, { headers: this.getHeaders() });
  }

  //Metodo para actualizar un paciente
  updatePaciente(endpoint: string, paciente: Paciente): Observable<any> {
    return this.http.put(`${this.baseUrl}/${endpoint}/${paciente.id}`, paciente, { headers: this.getHeaders() });
  }

  //Metodo para eliminar un paciente
  deletePaciente(endpoint: string, id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${endpoint}/${id}`);
  }



}

