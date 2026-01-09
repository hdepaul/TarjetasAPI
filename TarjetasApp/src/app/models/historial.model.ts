export interface HistorialTarjeta {
  idHistorico: number;
  idTarjeta: number;
  numeroTarjeta: string;
  estadoAnterior: string;
  estadoNuevo: string;
  fechaCambio: string;
  motivoCambio?: string;
}
