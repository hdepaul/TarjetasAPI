import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TarjetaGrid } from '../models/tarjeta.model';
import { Estado } from '../models/estado.model';
import { CambiarEstado } from '../models/cambiar-estado.model';
import { HistorialTarjeta } from '../models/historial.model';

@Injectable({
  providedIn: 'root'
})
export class TarjetaService {
  private apiUrl = 'http://localhost:5103/api/tarjetas';

  constructor(private http: HttpClient) { }

  obtenerTarjetas(): Observable<TarjetaGrid[]> {
    return this.http.get<TarjetaGrid[]>(this.apiUrl);
  }

  obtenerEstadosActivos(): Observable<Estado[]> {
    return this.http.get<Estado[]>(`${this.apiUrl}/estados`);
  }

  cambiarEstado(cambio: CambiarEstado): Observable<any> {
    return this.http.put(`${this.apiUrl}/cambiar-estado`, cambio);
  }

  obtenerHistorialPorTarjeta(idTarjeta: number): Observable<HistorialTarjeta[]> {
    return this.http.get<HistorialTarjeta[]>(`${this.apiUrl}/historial/${idTarjeta}`);
  }
}
