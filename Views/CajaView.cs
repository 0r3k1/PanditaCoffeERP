using System;
using System.Linq;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;
using ZFormat.Components;
using PanditaCoffe.Models;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    public class CajaView:ZPanel {
        private PedidoLogic _logica = new PedidoLogic();
        private ZApp _app;
        private DashboardView _dashboard;
        private string _cajeroActual;

        private ZTable _tablaCaja;
        private ZPanel _pnlFactura;

        public CajaView(ZApp app, DashboardView dashboard, string cajeroActual) {
            _app = app;
            _dashboard = dashboard;
            _cajeroActual = cajeroActual;

            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            ConstruirInterfaz();
            CargarPedidosPorCobrar();
            ConfigurarAtajosTeclado();
        }

        private void ConstruirInterfaz() {
            // --- LADO IZQUIERDO: PEDIDOS PENDIENTES DE PAGO ---
            var pnlLista = new ZPanel { Dock = ZDockMode.Left, Width = 55, BackgroundColor = ConsoleColor.Black };
            pnlLista.AddChild(new ZLabel("≡ CAJA Y FACTURACIÓN ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            _tablaCaja = new ZTable(new[] { "ID", "CLIENTE", "ESTADO", "TOTAL" }) {
                X = 2,
                Y = 3,
                Width = 50,
                IsFocusable = true,
                HeaderColor = ConsoleColor.Cyan,
                HeaderBackColor = ConsoleColor.DarkBlue
            };

            _tablaCaja.OnRowSelected += (fila) => {
                if(fila != null && int.TryParse(fila[0], out int id)) {
                    DibujarFactura(id);
                }
            };
            pnlLista.AddChild(_tablaCaja);

            // --- LADO DERECHO: VISTA PREVIA DE FACTURA ---
            _pnlFactura = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.DarkGray };
            _pnlFactura.AddChild(new ZLabel("🧾 VISTA PREVIA DE FACTURA") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });

            AddChild(pnlLista);
            AddChild(_pnlFactura);

            _app.FocusedControl = _tablaCaja;
            _tablaCaja.HasFocus = true;
        }

        private void CargarPedidosPorCobrar() {
            _tablaCaja.ClearRows();
            var porCobrar = _logica.ObtenerPedidosActivos();

            foreach(var p in porCobrar) {
                _tablaCaja.AddRow(new[] { p.Id.ToString(), p.ClienteNombre, p.Estado.ToString(), $"Q{p.Total:0.00}" });
            }
            _pnlFactura.ClearChildren();
        }

        private void DibujarFactura(int pedidoId) {
            _pnlFactura.ClearChildren();
            var p = _logica.ObtenerPedidosActivos().FirstOrDefault(x => x.Id == pedidoId);
            if(p == null)
                return;

            // Encabezado Empresa
            _pnlFactura.AddChild(new ZLabel("     ☕ PANDITA COFFE ERP ☕") { X = 2, Y = 2, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel("      NIT: 30695568-7") { X = 2, Y = 3, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel("   12 Calle, Zona 1, Ciudad") { X = 2, Y = 4, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.DarkGray });

            _pnlFactura.AddChild(new ZLabel("──────────────────────────────────────") { X = 2, Y = 5, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.DarkGray });

            // Datos del Pedido
            _pnlFactura.AddChild(new ZLabel($"ORDEN NO:   {p.Id:0000}") { X = 2, Y = 6, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel($"ATENDIÓ:    {p.UsuarioCreador}") { X = 2, Y = 7, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel($"CAJERO:     {_cajeroActual}") { X = 2, Y = 8, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel($"CLIENTE:    {p.ClienteNombre}") { X = 2, Y = 9, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });
            _pnlFactura.AddChild(new ZLabel($"HORA PEDIDO:{p.FechaCreacion:HH:mm}") { X = 2, Y = 10, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });

            _pnlFactura.AddChild(new ZLabel("──────────────────────────────────────") { X = 2, Y = 11, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.DarkGray });

            // Detalle de productos
            int y = 12;
            _pnlFactura.AddChild(new ZLabel("CANT   DESCRIPCIÓN         SUBTOTAL") { X = 2, Y = y++, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkGray });
            foreach(var d in p.Detalles) {
                // Formateamos para que parezca una columna de ticket
                string linea = $"{d.Cantidad,-6} {d.NombreProducto,-19} Q{d.Subtotal:0.00}";
                _pnlFactura.AddChild(new ZLabel(linea) { X = 2, Y = y++, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkGray });
            }

            _pnlFactura.AddChild(new ZLabel("──────────────────────────────────────") { X = 2, Y = y++, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.DarkGray });

            // Total
            _pnlFactura.AddChild(new ZLabel($"TOTAL A PAGAR:      Q{p.Total:0.00}") { X = 2, Y = y + 1, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.DarkGray });

            _dashboard.ContenedorPrincipal.UpdateLayout();
        }

        private void ConfigurarAtajosTeclado() {
            _app.OnGlobalKeyPressed += (key) => {
                if(!_dashboard.ContenedorPrincipal.Children.Contains(this))
                    return;

                if(key.Key == ConsoleKey.F1)
                    ProcesarCobro("Efectivo");
                else if(key.Key == ConsoleKey.F2)
                    ProcesarCobro("Tarjeta");
            };
        }

        private void ProcesarCobro(string metodoPago) {
            var fila = _tablaCaja.GetSelectedRow();
            if(fila == null || !int.TryParse(fila[0], out int id))
                return;

            string resultado = _logica.CobrarPedido(id, metodoPago);

            if(resultado == "OK") {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "COBRO EXITOSO", $"Factura #{id:0000} pagada con {metodoPago}.");
                CargarPedidosPorCobrar();
                _app.FocusedControl = _tablaCaja;
            } else {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ERROR", resultado);
            }
        }
    }
}