using System;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class DashboardView:ZPanel {
        private ZLabel lblUsuarioLogueado;
        public ZList MenuLateral { get; private set; }
        public ZLabel LblFooter { get; private set; }
        // Contenedor dinámico
        public ZPanel ContenedorPrincipal { get; private set; }

        public DashboardView(ZApp app) {
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            // --- HEADER ---
            var header = new ZPanel { Dock = ZDockMode.Top, Height = 3, BackgroundColor = ConsoleColor.DarkBlue, ZIndex = 100 };
            lblUsuarioLogueado = new ZLabel("👤 Invitado") { X = 2, Y = 1, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkBlue };
            var lblTitulo = new ZLabel("☕ PANDITA COFFE ERP") { X = app.RootLayout.Width / 2 - 10, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.DarkBlue };
            var lblReloj = new ZLabel("00:00:00") { X = app.RootLayout.Width - 12, Y = 1, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.DarkBlue };

            header.AddChild(lblUsuarioLogueado);
            header.AddChild(lblTitulo);
            header.AddChild(lblReloj);

            var timerReloj = app.CreateTimer(1000);
            timerReloj.OnTick += () => lblReloj.Text = DateTime.Now.ToString("hh:mm:ss");
            timerReloj.Start();
            app.OnUpdate += () => timerReloj.Update();

            // --- FOOTER ---
            var footer = new ZPanel { Dock = ZDockMode.Bottom, Height = 1, BackgroundColor = ConsoleColor.DarkGray, ZIndex = 100 };
            LblFooter = new ZLabel(" [TAB] Navegar | [ENTER] Seleccionar | [↑↓] Mover Menú | [ESC] Cerrar | [F10] Salir ") {
                X = 2,
                Y = 0,
                ForegroundColor = ConsoleColor.Black,
                BackgroundColor = ConsoleColor.DarkGray
            };
            footer.AddChild(LblFooter);

            // --- BODY & MENU ---
            var body = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.Black, ZIndex = 50 };
            var sidebar = new ZPanel { Dock = ZDockMode.Left, Width = 20, BackgroundColor = ConsoleColor.DarkMagenta };

            MenuLateral = new ZList { X = 0, Y = 1, Width = 20, Height = 15, IsFocusable = true, SelectedBackColor = ConsoleColor.White, SelectedForeColor = ConsoleColor.Black, BackgroundColor = ConsoleColor.DarkMagenta };
            MenuLateral.Items.AddRange(new[] {
                new ZListItem("Usuarios", "👤"),
                new ZListItem("Ventas", "💰"),
                new ZListItem("Pedidos", "🛒"),
                new ZListItem("Caja", "🧾"),
                new ZListItem("Reportes", "📊"),
                new ZListItem("Inventario", "📦"),
                new ZListItem("Clientes", "🤝"),
                new ZListItem("Acerca de", "☆")
            });

            sidebar.AddChild(MenuLateral);
            body.AddChild(sidebar);

            // 💡 Inicializamos el Contenedor Principal y cargamos el Inicio
            ContenedorPrincipal = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.Black };
            MostrarInicio();
            body.AddChild(ContenedorPrincipal);

            AddChild(header);
            AddChild(footer);
            AddChild(body);
        }

        public void SetUsuario(string username) {
            lblUsuarioLogueado.Text = $"👤 {username.ToUpper()}";
        }

        // Métodos para cambiar de vista fácilmente
        public void MostrarInicio() {
            ContenedorPrincipal.ClearChildren();
            ContenedorPrincipal.AddChild(new WelcomeView());
            ContenedorPrincipal.UpdateLayout();
        }

        public void CargarVista(ZPanel nuevaVista) {
            ContenedorPrincipal.ClearChildren();
            ContenedorPrincipal.AddChild(nuevaVista);
            ContenedorPrincipal.UpdateLayout();
        }

        public void CambiarFooter(string texto) {
            LblFooter.Text = texto;
        }
    }
}