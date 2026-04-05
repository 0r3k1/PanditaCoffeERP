using System;
using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Components;
using ZFormat.Controls;
using ZFormat.Core;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class PedidosView:ZPanel {
        private PedidoLogic _logica = new PedidoLogic();
        private ZApp _app;
        private DashboardView _dashboard;

        private ZTable _tablaPedidos;
        private ZPanel _pnlDetalles; // Panel derecho para ver qué preparar

        public PedidosView(ZApp app, DashboardView dashboard) {
            _app = app;
            _dashboard = dashboard;

            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            ConstruirInterfaz();
            CargarPedidos();
            ConfigurarAtajosTeclado();
        }

        private void ConstruirInterfaz() {
            // --- LADO IZQUIERDO: LISTA DE PEDIDOS ---
            var pnlLista = new ZPanel { Dock = ZDockMode.Left, Width = 60, BackgroundColor = ConsoleColor.Black };
            pnlLista.AddChild(new ZLabel("≡ MONITOR DE COCINA Y PEDIDOS ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            _tablaPedidos = new ZTable(new[] { "ID", "HORA", "CLIENTE", "ESTADO" }) {
                X = 2,
                Y = 3,
                Width = 56,
                IsFocusable = true,
                HeaderColor = ConsoleColor.Cyan,
                HeaderBackColor = ConsoleColor.DarkBlue
            };

            // 💡 Al seleccionar un pedido (Enter), mostramos sus detalles a la derecha
            _tablaPedidos.OnRowSelected += (fila) => {
                if(fila != null && int.TryParse(fila[0], out int id)) {
                    MostrarDetallesPedido(id);
                }
            };
            pnlLista.AddChild(_tablaPedidos);

            // --- LADO DERECHO: DETALLES DEL PEDIDO ---
            _pnlDetalles = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.DarkGray };
            _pnlDetalles.AddChild(new ZLabel("🧾 DETALLE DE LA ORDEN") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });
            _pnlDetalles.AddChild(new ZLabel("Seleccione un pedido para ver los detalles.") { X = 2, Y = 3, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });

            AddChild(pnlLista);
            AddChild(_pnlDetalles);

            _app.FocusedControl = _tablaPedidos;
            _tablaPedidos.HasFocus = true;
        }

        private void CargarPedidos() {
            _tablaPedidos.ClearRows();
            var activos = _logica.ObtenerPedidosActivos(); // Solo trae Pendientes, En Preparación y Servidos

            foreach(var p in activos) {
                // Formateamos la hora para que sea fácil de leer (ej. 14:30)
                string hora = p.FechaCreacion.ToString("HH:mm");
                _tablaPedidos.AddRow(new[] { p.Id.ToString(), hora, p.ClienteNombre, p.Estado.ToString() });
            }
        }

        private void MostrarDetallesPedido(int pedidoId) {
            _pnlDetalles.ClearChildren();

            // Volvemos a poner el título
            _pnlDetalles.AddChild(new ZLabel($"🧾 DETALLE DE LA ORDEN #{pedidoId}") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });

            var pedido = _logica.ObtenerPedidosActivos().FirstOrDefault(p => p.Id == pedidoId);
            if(pedido == null)
                return;

            // Datos generales
            _pnlDetalles.AddChild(new ZLabel($"Atendido por: {pedido.UsuarioCreador}") { X = 2, Y = 3, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkGray });
            _pnlDetalles.AddChild(new ZLabel($"Estado actual: {pedido.Estado}") { X = 2, Y = 4, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });

            _pnlDetalles.AddChild(new ZLabel("──────────────────────────────────") { X = 2, Y = 5, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkGray });

            // Lista de productos a preparar
            int y = 7;
            foreach(var d in pedido.Detalles) {
                _pnlDetalles.AddChild(new ZLabel($"{d.Cantidad}x") { X = 2, Y = y, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.DarkGray });
                _pnlDetalles.AddChild(new ZLabel(d.NombreProducto) { X = 6, Y = y, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
                y++;
            }

            _dashboard.ContenedorPrincipal.UpdateLayout(); // Forzamos redibujado
        }

        private void ConfigurarAtajosTeclado() {
            _app.OnGlobalKeyPressed += (key) => {
                if(!_dashboard.ContenedorPrincipal.Children.Contains(this))
                    return;

                if(key.Key == ConsoleKey.F5) {
                    // Refrescar manualmente si la cocina quiere ver si hay nuevos
                    CargarPedidos();
                } else if(key.Key == ConsoleKey.Spacebar) {
                    // 💡 ESPACIO PARA AVANZAR ESTADO
                    AvanzarEstadoPedido();
                }
            };
        }

        private void AvanzarEstadoPedido() {
            var fila = _tablaPedidos.GetSelectedRow();
            if(fila == null || !int.TryParse(fila[0], out int id))
                return;

            var pedido = _logica.ObtenerPedidosActivos().FirstOrDefault(p => p.Id == id);
            if(pedido == null)
                return;

            EstadoPedido nuevoEstado = pedido.Estado;

            // Lógica de avance: Pendiente -> EnPreparacion -> Servido
            if(pedido.Estado == EstadoPedido.Pendiente)
                nuevoEstado = EstadoPedido.EnPreparacion;
            else if(pedido.Estado == EstadoPedido.EnPreparacion)
                nuevoEstado = EstadoPedido.Servido;
            else if(pedido.Estado == EstadoPedido.Servido)
                return; // Ya está servido, el cajero debe marcarlo Pagado.

            _logica.CambiarEstado(id, nuevoEstado);

            // Recargamos todo para reflejar el cambio
            CargarPedidos();
            MostrarDetallesPedido(id);
        }
    }
}