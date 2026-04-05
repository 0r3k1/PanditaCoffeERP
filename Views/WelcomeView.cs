using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Controls;
using ZFormat.Core;
using ZFormat.Layouts;
using ZFormat.Utils;

namespace PanditaCoffe.Views {
    public class WelcomeView:ZPanel {
        // 💡 Instanciamos las lógicas para leer la base de datos JSON
        private PedidoLogic _pedidoLogic = new PedidoLogic();
        private ProductoLogic _productoLogic = new ProductoLogic();

        public WelcomeView() {
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            // 1. Panel para el ASCII Art
            var pnlAscii = new ZPanel { X = 2, Y = 1, Width = 75, Height = 26, BackgroundColor = ConsoleColor.Black };

            string[] pandaAscii = {
                "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣶⣿⣿⣿⣿⣷⡀⣀⣠⡤⠤⠤⠤⠤⠤⣄⣀⡀⣴⣿⣿⣿⣿⣷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⠟⠋⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠛⢿⣿⣿⣿⣿⣿⣇⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠀⢸⣿⣿⣿⣿⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢿⣿⣿⣿⡟⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⢿⡿⠁⠀⠀⠀⣠⣤⣤⣄⠀⠀⠀⠀⢠⣤⣤⣄⡀⠀⠀⠀⢻⡿⠟⠁⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⠃⠀⠀⢀⣾⣿⣿⣿⡟⣀⣀⣀⣀⢸⣿⣿⣿⣷⡄⠀⠀⠀⣧⡀⣀⡀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⢀⣀⡀⡟⠀⠀⠀⢸⣿⣿⣿⡏⠘⢿⣿⣿⣿⠏⠙⣿⣿⣿⡇⢀⣴⣾⡿⢿⡿⢿⣶⣦⡀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⣴⣾⣿⣿⣿⣿⣶⣄⠀⠀⠻⣿⠿⠃⠠⣀⣨⣏⣀⡀⠀⠻⠿⡿⠁⢸⣿⣹⡷⠿⠿⢿⣍⣿⡇⠀⠀⠀⠀",
                "⣀⣀⣀⣀⣰⣿⣿⣿⣿⣿⣿⣿⣿⣧⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣀⣘⣿⣿⣄⣀⣀⣀⣿⣿⣇⣀⣀⣀⣤",
                "⠀⠀⠀⠀⠘⠿⢿⣿⣿⣿⣿⣿⠿⠏⠀⠀⠀Versión 1.0.0 ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀",
                "⠀⠀⠀⠀⠀⠀⠀⠈⠉⠉⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀",
                "      ██████╗  █████╗ ███╗   ██╗██████╗ ██╗████████╗ █████╗ ",
                "      ██╔══██╗██╔══██╗████╗  ██║██╔══██╗██║╚══██╔══╝██╔══██╗",
                "      ██████╔╝███████║██╔██╗ ██║██║  ██║██║   ██║   ███████║",
                "      ██╔═══╝ ██╔══██║██║╚██╗██║██║  ██║██║   ██║   ██╔══██║",
                "      ██║     ██║  ██║██║ ╚████║██████╔╝██║   ██║   ██║  ██║",
                "      ╚═╝     ╚═╝  ╚═╝╚═╝  ╚═══╝╚═════╝ ╚═╝   ╚═╝   ╚═╝  ╚═╝",
                "                                                            ",
                "             ██████╗ ██████╗ ███████╗███████╗███████╗       ",
                "            ██╔════╝██╔═══██╗██╔════╝██╔════╝██╔════╝       ",
                "            ██║     ██║   ██║█████╗  █████╗  █████╗         ",
                "            ██║     ██║   ██║██╔══╝  ██╔══╝  ██╔══╝         ",
                "            ╚██████╗╚██████╔╝██║     ██║     ███████╗       ",
                "             ╚═════╝ ╚═════╝ ╚═╝     ╚═╝     ╚══════╝       "
            };

            for(int i = 0; i < pandaAscii.Length; i++) {
                ConsoleColor colorLinea = (i > 10) ? ConsoleColor.Cyan : ConsoleColor.White;
                pnlAscii.AddChild(new ZLabel(pandaAscii[i]) {
                    X = 0,
                    Y = i,
                    ForegroundColor = colorLinea,
                    BackgroundColor = ConsoleColor.Black,
                    Width = 75
                });
            }

            // ==========================================
            // 💡 LÓGICA DE DATOS EN TIEMPO REAL
            // ==========================================
            var pedidosActivos = _pedidoLogic.ObtenerPedidosActivos(); // Trae los que no están pagados ni cancelados

            int cantPendientes = pedidosActivos.Count(p => p.Estado == EstadoPedido.Pendiente);
            int cantPreparacion = pedidosActivos.Count(p => p.Estado == EstadoPedido.EnPreparacion);
            int cantPorCobrar = pedidosActivos.Count(p => p.Estado == EstadoPedido.Servido);

            // Clientes únicos esperando (basado en el nombre en los pedidos activos)
            int clientesEsperando = pedidosActivos.Select(p => p.ClienteNombre).Distinct().Count();

            // Productos con stock igual o menor a 5
            int stockCritico = _productoLogic.ObtenerProductos().Count(p => p.Stock <= 5);

            // ==========================================
            // 2. PANEL DE ESTADÍSTICAS (Minimalista y Dinámico)
            // ==========================================
            var pnlStats = new ZPanel {
                X = 82,
                Y = 3,
                Width = 25,
                Height = 18, // Altura aumentada a 18
                BackgroundColor = ConsoleColor.Black,
                ZIndex = 100,
            };

            pnlStats.AddChild(new ZLabel("┌────────────────┐") { X = 0, Y = 0, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel("│  ESTADISTICAS  │") { X = 0, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel("└────────────────┘") { X = 0, Y = 2, ForegroundColor = ConsoleColor.DarkCyan, BackgroundColor = ConsoleColor.Black });

            // --- ESTADOS DE PEDIDOS ---
            pnlStats.AddChild(new ZLabel(" ORDENES HOY") { X = 2, Y = 4, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.Black });

            pnlStats.AddChild(new ZLabel($"{ZIconos.Reloj} Pen:") { X = 1, Y = 5, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel(cantPendientes.ToString()) { X = 9, Y = 5, ForegroundColor = ConsoleColor.Red, BackgroundColor = ConsoleColor.Black }); // Rojo

            pnlStats.AddChild(new ZLabel("🍳 Coc:") { X = 2, Y = 6, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel(cantPreparacion.ToString()) { X = 9, Y = 6, ForegroundColor = ConsoleColor.DarkGray, BackgroundColor = ConsoleColor.Black }); // Gris

            pnlStats.AddChild(new ZLabel($"{ZIconos.Dinero} Cob:") { X = 2, Y = 7, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel(cantPorCobrar.ToString()) { X = 10, Y = 7, ForegroundColor = ConsoleColor.Green, BackgroundColor = ConsoleColor.Black }); // Verde

            // --- CLIENTES ESPERANDO ---
            pnlStats.AddChild(new ZLabel(" EN ESPERA") { X = 2, Y = 9, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel($"{ZIconos.Usuario} :") { X = 6, Y = 10, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel(clientesEsperando.ToString()) { X = 10, Y = 10, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.Black });

            // --- INVENTARIO CRÍTICO ---
            pnlStats.AddChild(new ZLabel(" AGOTANDOSE") { X = 2, Y = 12, ForegroundColor = ConsoleColor.Gray, BackgroundColor = ConsoleColor.Black });
            pnlStats.AddChild(new ZLabel($"{ZIconos.Paquete} :") { X = 4, Y = 13, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });
            // Pintamos en rojo si hay peligro, gris oscuro si está todo bien (0 agotándose)
            ConsoleColor colorInv = stockCritico > 0 ? ConsoleColor.Red : ConsoleColor.DarkGray;
            pnlStats.AddChild(new ZLabel(stockCritico.ToString()) { X = 8, Y = 13, ForegroundColor = colorInv, BackgroundColor = ConsoleColor.Black });

            AddChild(pnlAscii);
            AddChild(pnlStats);
        }
    }
}
