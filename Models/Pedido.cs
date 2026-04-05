using System;
using System.Collections.Generic;

namespace PanditaCoffe.Models {

    public enum EstadoPedido {
        Pendiente,   // Recién creado por el cajero/mesero
        EnPreparacion, // El barista lo está haciendo
        Servido,     // Entregado al cliente
        Pagado,      // Ya pasó por caja
        Cancelado    // Se anuló
    }

    public class DetallePedido {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } // Lo guardamos por si el producto original cambia de nombre en el futuro
        public int Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double Subtotal => Cantidad * PrecioUnitario;
    }

    public class Pedido {
        public int Id { get; set; }
        public string ClienteNombre { get; set; }
        public string UsuarioCreador { get; set; } // Quien tomó la orden
        public string MesaOVenta { get; set; } // Ej: "Mesa 4" o "Para Llevar"
        public string MetodoPago { get; set; } // Ej: Efectivo, Tarjeta, Transferencia

        public EstadoPedido Estado { get; set; }

        // Tiempos
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaServido { get; set; } // Con '?' porque puede ser nulo si no se ha servido
        public DateTime? FechaPagado { get; set; }

        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

        // El total se calcula automáticamente sumando los subtotales
        public double Total {
            get {
                double suma = 0;
                foreach(var d in Detalles)
                    suma += d.Subtotal;
                return suma;
            }
        }
    }
}