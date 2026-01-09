import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TarjetaService } from '../../services/tarjeta.service';
import { TarjetaGrid } from '../../models/tarjeta.model';
import { HistorialTarjeta } from '../../models/historial.model';

@Component({
  selector: 'app-historial-grid',
  imports: [CommonModule, FormsModule],
  templateUrl: './historial-grid.html',
  styleUrl: './historial-grid.css',
})
export class HistorialGridComponent implements OnInit {
  tarjetas: TarjetaGrid[] = [];
  historial: HistorialTarjeta[] = [];
  tarjetaSeleccionada: number = 0;
  cargando: boolean = false;

  constructor(
    private tarjetaService: TarjetaService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.cargarTarjetas();
  }

  cargarTarjetas(): void {
    this.cargando = true;
    this.tarjetaService.obtenerTarjetas().subscribe({
      next: (tarjetas) => {
        this.tarjetas = tarjetas;
        this.cargando = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error al cargar tarjetas:', error);
        this.cargando = false;
        this.cdr.detectChanges();
      }
    });
  }

  cargarHistorial(): void {
    if (!this.tarjetaSeleccionada) {
      this.historial = [];
      this.cdr.detectChanges();
      return;
    }

    this.cargando = true;
    this.tarjetaService.obtenerHistorialPorTarjeta(this.tarjetaSeleccionada).subscribe({
      next: (historial) => {
        this.historial = historial;
        this.cargando = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error al cargar histórico:', error);
        this.cargando = false;
        this.cdr.detectChanges();
      }
    });
  }

  formatearFecha(fecha: string): string {
    const fechaObj = new Date(fecha);
    return fechaObj.toLocaleString('es-AR', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    });
  }

  get tarjetaActual(): TarjetaGrid | undefined {
    return this.tarjetas.find(t => t.idTarjeta === this.tarjetaSeleccionada);
  }
}
