using System;
using System.Collections.Generic;
using System.Linq;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;
using ZFormat.Components;
using PanditaCoffe.Models;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    public class VentasView:ZPanel {
        private ProductoLogic _productoLogic = new ProductoLogic();
        private PedidoLogic _pedidoLogic = new PedidoLogic();
        private ZApp _app;
        private DashboardView _dashboard;
        private string _usuarioLogueado;

        private ZTable _tablaProductos;
        private ZTable _tablaTicket;
        private ZLabel _lblTotal;
        private ZInput _txtCliente;
        private ZInput _txtBuscarProducto;

        private List<DetallePedido> _carrito = new List<DetallePedido>();

        public VentasView(ZApp app, DashboardView dashboard, string usuarioLogueado) {
            _app = app;
            _dashboard = dashboard;
            _usuarioLogueado = usuarioLogueado;

            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            ConstruirInterfaz();
            CargarProductos();
            ConfigurarAtajosTeclado();
        }

        private void ConstruirInterfaz() {
            // --- LADO IZQUIERDO: CATÁLOGO DE PRODUCTOS ---
            var pnlCatalogo = new ZPanel { Dock = ZDockMode.Left, Width = 55, BackgroundColor = ConsoleColor.Black };

            pnlCatalogo.AddChild(new ZLabel("≡ CATÁLOGO DE PRODUCTOS ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            _txtBuscarProducto = new ZInput { Label = "🔍 Buscar: ", X = 2, Y = 3, Width = 30, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            _txtBuscarProducto.OnValueChanged += (termino) => _tablaProductos.FilterTerm = termino;
            pnlCatalogo.AddChild(_txtBuscarProducto);

            _tablaProductos = new ZTable(new[] { "ID", "PRODUCTO", "PRECIO", "STOCK" }) {
                X = 2,
                Y = 5,
                Width = 50,
                IsFocusable = true,
                HeaderColor = ConsoleColor.Cyan,
                HeaderBackColor = ConsoleColor.DarkBlue
            };

            // 💡 Al presionar Enter en un producto, lo agregamos al carrito
            _tablaProductos.OnRowSelected += (fila) => {
                if(fila != null && int.TryParse(fila[0], out int id)) {
                    AgregarAlCarrito(id);
                }
            };
            pnlCatalogo.AddChild(_tablaProductos);


            // --- LADO DERECHO: TICKET / CARRITO ---
            var pnlTicket = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.DarkCyan }; // Color de fondo diferente para el ticket

            pnlTicket.AddChild(new ZLabel("🛒 TICKET DE VENTA") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkCyan });

            _txtCliente = new ZInput { Label = "Cliente: ", X = 2, Y = 3, Width = 35, Value = "C/F", IsFocusable = true, BackgroundColor = ConsoleColor.DarkCyan };
            pnlTicket.AddChild(_txtCliente);

            _tablaTicket = new ZTable(new[] { "CANT", "PRODUCTO", "SUBTOTAL" }) {
                X = 2,
                Y = 5,
                Width = 40,
                IsFocusable = false, // No navegamos aquí para hacerlo rápido
                HeaderColor = ConsoleColor.Black,
                HeaderBackColor = ConsoleColor.Gray
            };
            pnlTicket.AddChild(_tablaTicket);

            _lblTotal = new ZLabel("TOTAL: Q 0.00") { X = 2, Y = 18, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Red };
            pnlTicket.AddChild(_lblTotal);

            // Armamos la pantalla
            AddChild(pnlCatalogo);
            AddChild(pnlTicket);

            // Foco inicial
            _app.FocusedControl = _tablaProductos;
            _tablaProductos.HasFocus = true;
        }

        private void CargarProductos() {
            _tablaProductos.ClearRows();
            foreach(var p in _productoLogic.ObtenerProductos()) {
                _tablaProductos.AddRow(new[] { p.Id.ToString(), p.Nombre, $"Q{p.Precio:0.00}", p.Stock.ToString() });
            }
        }

        private void AgregarAlCarrito(int productoId) {
            var producto = _productoLogic.ObtenerProductos().FirstOrDefault(p => p.Id == productoId);
            if(producto == null)
                return;

            // Verificamos si ya está en el carrito
            var detalleExistente = _carrito.FirstOrDefault(d => d.ProductoId == producto.Id);

            if(detalleExistente != null) {
                // Validación rápida de stock
                if(detalleExistente.Cantidad >= producto.Stock) {
                    ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "STOCK INSUFICIENTE", $"No hay más {producto.Nombre} en inventario.");
                    return;
                }
                detalleExistente.Cantidad++;
            } else {
                if(producto.Stock <= 0) {
                    ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "STOCK AGOTADO", $"El producto {producto.Nombre} está agotado.");
                    return;
                }
                _carrito.Add(new DetallePedido {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = 1,
                    PrecioUnitario = producto.Precio
                });
            }

            ActualizarTicketVisual();
        }

        private void ActualizarTicketVisual() {
            _tablaTicket.ClearRows();
            double total = 0;

            foreach(var d in _carrito) {
                _tablaTicket.AddRow(new[] { d.Cantidad.ToString(), d.NombreProducto, $"Q{d.Subtotal:0.00}" });
                total += d.Subtotal;
            }

            _lblTotal.Text = $" TOTAL: Q {total:0.00} ";

            // Forzar actualización visual
            _dashboard.ContenedorPrincipal.UpdateLayout();
        }

        private void ConfigurarAtajosTeclado() {
            _app.OnGlobalKeyPressed += (key) => {
                if(!_dashboard.ContenedorPrincipal.Children.Contains(this))
                    return;

                if(key.Key == ConsoleKey.F5) { // F5 PARA ENVIAR EL PEDIDO
                    ProcesarVenta();
                } else if(key.Key == ConsoleKey.Delete && _carrito.Count > 0) { // Limpiar carrito
                    _carrito.Clear();
                    ActualizarTicketVisual();
                }
            };
        }

        private void ProcesarVenta() {
            if(_carrito.Count == 0) {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "CARRITO VACÍO", "Agrega al menos un producto para generar el pedido.");
                return;
            }

            // 1. Creamos el objeto Pedido
            Pedido nuevoPedido = new Pedido {
                ClienteNombre = string.IsNullOrWhiteSpace(_txtCliente.Value) ? "C/F" : _txtCliente.Value,
                UsuarioCreador = _usuarioLogueado,
                MesaOVenta = "Punto de Venta", // Aquí podrías preguntar qué mesa es, por ahora lo dejamos genérico
                Detalles = new List<DetallePedido>(_carrito)
            };

            // 2. Lo enviamos a la capa lógica
            string resultado = _pedidoLogic.CrearNuevoPedido(nuevoPedido);

            if(resultado == "OK") {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ÉXITO", "Pedido enviado a cocina correctamente.", ConsoleColor.Green);

                // 3. Limpiamos la pantalla para la siguiente venta
                _carrito.Clear();
                _txtCliente.Value = "C/F";
                ActualizarTicketVisual();
            } else {
                ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ERROR", resultado);
            }
        }
    }
}