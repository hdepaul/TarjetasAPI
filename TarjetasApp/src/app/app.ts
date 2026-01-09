import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TarjetaGridComponent } from './components/tarjeta-grid/tarjeta-grid';
import { HistorialGridComponent } from './components/historial-grid/historial-grid';

@Component({
  selector: 'app-root',
  imports: [CommonModule, TarjetaGridComponent, HistorialGridComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  title = 'Sistema de Gestión de Tarjetas';
  vistaActual: 'tarjetas' | 'historial' = 'tarjetas';

  cambiarVista(vista: 'tarjetas' | 'historial'): void {
    this.vistaActual = vista;
  }
}
