using System;
using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using PanditaCoffe.Data;

namespace PanditaCoffe.Logic {
    public class PedidoLogic {
        private PedidoData _datos = new PedidoData();

        public List<Pedido> ObtenerPedidosActivos() {
            // Solo devolvemos los que no están pagados ni cancelados para la vista de cocina
            return _datos.ObtenerTodos()
                .Where(p => p.Estado != EstadoPedido.Pagado && p.Estado != EstadoPedido.Cancelado)
                .ToList();
        }

        public List<Pedido> ObtenerHistorialCompleto() {
            return _datos.ObtenerTodos();
        }

        public string CrearNuevoPedido(Pedido pedido) {
            if(pedido.Detalles == null || pedido.Detalles.Count == 0) {
                return "ERROR: Un pedido no puede estar vacío.";
            }

            pedido.Estado = EstadoPedido.Pendiente;
            pedido.FechaCreacion = DateTime.Now;

            _datos.Crear(pedido);
            return "OK";
        }

        public string CambiarEstado(int pedidoId, EstadoPedido nuevoEstado) {
            var pedido = _datos.ObtenerTodos().FirstOrDefault(p => p.Id == pedidoId);
            if(pedido == null)
                return "ERROR: Pedido no encontrado.";

            pedido.Estado = nuevoEstado;

            if(nuevoEstado == EstadoPedido.Servido) {
                pedido.FechaServido = DateTime.Now;
            } else if(nuevoEstado == EstadoPedido.Pagado) {
                pedido.FechaPagado = DateTime.Now;
            }

            _datos.Actualizar(pedido);
            return "OK";
        }

        public string CobrarPedido(int pedidoId, string metodoPago) {
            var pedido = _datos.ObtenerTodos().FirstOrDefault(p => p.Id == pedidoId);
            if(pedido == null)
                return "ERROR: Pedido no encontrado.";
            if(pedido.Estado == EstadoPedido.Pagado)
                return "ERROR: El pedido ya está pagado.";

            pedido.Estado = EstadoPedido.Pagado;
            pedido.FechaPagado = DateTime.Now;
            pedido.MetodoPago = metodoPago;

            _datos.Actualizar(pedido);
            return "OK";
        }
    }
}