import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TarjetaService } from '../../services/tarjeta.service';
import { TarjetaGrid } from '../../models/tarjeta.model';
import { Estado } from '../../models/estado.model';
import { CambiarEstado } from '../../models/cambiar-estado.model';

@Component({
  selector: 'app-tarjeta-grid',
  imports: [CommonModule, FormsModule],
  templateUrl: './tarjeta-grid.html',
  styleUrl: './tarjeta-grid.css',
})
export class TarjetaGridComponent implements OnInit {
  tarjetas: TarjetaGrid[] = [];
  tarjetasFiltradas: TarjetaGrid[] = [];
  estados: Estado[] = [];
  tarjetaSeleccionada: TarjetaGrid | null = null;
  nuevoEstado: number = 0;
  motivoCambio: string = '';
  cargando: boolean = false;
  mostrarFormulario: boolean = false;

  // Filtros
  filtroEstado: string = '';
  filtroDocumento: string = '';

  constructor(
    private tarjetaService: TarjetaService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.cargarTarjetas();
    this.cargarEstadosParaFiltro();
  }

  cargarTarjetas(): void {
    this.cargando = true;
    this.tarjetaService.obtenerTarjetas().subscribe({
      next: (tarjetas) => {
        this.tarjetas = tarjetas.map(t => ({
          ...t,
          estaVencida: this.verificarVencimiento(t.vencimiento)
        }));
        this.aplicarFiltros();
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

  cargarEstadosParaFiltro(): void {
    this.tarjetaService.obtenerEstadosActivos().subscribe({
      next: (estados) => {
        this.estados = estados;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error al cargar estados:', error);
      }
    });
  }

  aplicarFiltros(): void {
    this.tarjetasFiltradas = this.tarjetas.filter(tarjeta => {
      const cumpleFiltroEstado = !this.filtroEstado ||
        tarjeta.estadoActual.toLowerCase().includes(this.filtroEstado.toLowerCase());

      const cumpleFiltroDocumento = !this.filtroDocumento ||
        tarjeta.documentoCliente.includes(this.filtroDocumento);

      return cumpleFiltroEstado && cumpleFiltroDocumento;
    });
  }

  limpiarFiltros(): void {
    this.filtroEstado = '';
    this.filtroDocumento = '';
    this.aplicarFiltros();
  }

  verificarVencimiento(vencimiento: string): boolean {
    const hoy = new Date();
    const fechaVencimiento = new Date(vencimiento);
    return fechaVencimiento < hoy;
  }

  seleccionarTarjeta(tarjeta: TarjetaGrid): void {
    this.tarjetaSeleccionada = tarjeta;
    this.nuevoEstado = 0;
    this.motivoCambio = '';
    this.mostrarFormulario = true;
  }

  cambiarEstado(): void {
    if (!this.tarjetaSeleccionada || !this.nuevoEstado) {
      return;
    }

    const cambio: CambiarEstado = {
      idTarjeta: this.tarjetaSeleccionada.idTarjeta,
      idNuevoEstado: this.nuevoEstado,
      motivoCambio: this.motivoCambio || undefined
    };

    this.cargando = true;
    this.tarjetaService.cambiarEstado(cambio).subscribe({
      next: () => {
        this.cargarTarjetas();
        this.cerrarFormulario();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error al cambiar estado:', error);
        this.cargando = false;
        this.cdr.detectChanges();
      }
    });
  }

  cerrarFormulario(): void {
    this.mostrarFormulario = false;
    this.tarjetaSeleccionada = null;
    this.nuevoEstado = 0;
    this.motivoCambio = '';
  }
}
