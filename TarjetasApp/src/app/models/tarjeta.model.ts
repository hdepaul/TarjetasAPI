export interface TarjetaGrid {
  idTarjeta: number;
  numeroTarjeta: string;
  nombreEmbozado: string;
  vencimiento: string;
  nombreCliente: string;
  documentoCliente: string;
  idEstadoActual: number;
  estadoActual: string;
  estaVencida?: boolean;
}
