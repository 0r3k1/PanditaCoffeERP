using System;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;
using PanditaCoffe.Views;

namespace PanditaCoffe {
    class Program {
        static void Main() {
            ZTheme.SetTheme("terminal-azul");
            ZApp app = new ZApp("Pandita Coffe - ERP");

            var dashboard = new DashboardView(app) { IsVisible = false };
            var login = new LoginView(app.RootLayout.Width, app.RootLayout.Height);

            // Evento Login Exitoso

            login.OnLoginSuccess += (usuarioLogueado) => {
                login.IsVisible = false;
                dashboard.IsVisible = true;
                dashboard.SetUsuario(usuarioLogueado.Username); // Asumiendo que ahora recibes el objeto Usuario

                app.RootLayout.BackgroundColor = ConsoleColor.Black;
                app.RootLayout.UpdateLayout();

                app.FocusedControl = dashboard.MenuLateral;
                dashboard.MenuLateral.HasFocus = true;

                // 💡 LÓGICA DEL MENÚ LATERAL (AQUÍ INYECTAMOS LA VISTA DE USUARIOS)
                dashboard.MenuLateral.OnItemSelected += (item) => {
                    
                    if(item.Text.Contains("Usuarios")) {
                        // --- VISTA DE USUARIOS ---
                        var vistaUsuarios = new UsuariosView(app, dashboard, usuarioLogueado.Rol);
                        dashboard.CargarVista(vistaUsuarios);

                        string atajos = (usuarioLogueado.Rol.ToLower() == "administrador")
                            ? " [TAB] Navegar | [N] Nuevo | [ENTER/F2] Editar | [DEL] Borrar | [ESC] Cerrar "
                            : " [TAB] Navegar | [ESC] Cerrar (Solo Lectura) ";
                        dashboard.CambiarFooter(atajos);
                    } else if(item.Text.Contains("Inventario")) {
                        // --- VISTA DE INVENTARIO ---
                        var vistaProductos = new ProductosView(app, dashboard, usuarioLogueado.Rol);
                        dashboard.CargarVista(vistaProductos);

                        string atajos = (usuarioLogueado.Rol.ToLower() == "administrador")
                            ? " [TAB] Navegar | [N] Nuevo | [ENTER/F2] Editar | [DEL] Borrar | [ESC] Cerrar "
                            : " [TAB] Navegar | [ESC] Cerrar (Solo Lectura) ";
                        dashboard.CambiarFooter(atajos);
                    } else if(item.Text.Contains("Clientes")) {
                        // --- VISTA DE CLIENTES ---
                        var vistaClientes = new ClientesView(app, dashboard, usuarioLogueado.Rol);
                        dashboard.CargarVista(vistaClientes);

                        string atajos = (usuarioLogueado.Rol.ToLower() == "administrador")
                            ? " [TAB] Navegar | [N] Nuevo | [ENTER/F2] Editar | [DEL] Borrar | [ESC] Cerrar "
                            : " [TAB] Navegar | [ESC] Cerrar (Solo Lectura) ";
                        dashboard.CambiarFooter(atajos);
                    } else if(item.Text.Contains("Ventas")) {
                        // --- VISTA DE POS ( PUNTO DE VENTA ) ---
                        var vistaVentas = new VentasView(app, dashboard, usuarioLogueado.Username); // Pasamos el Username para saber quién cobra
                        dashboard.CargarVista(vistaVentas);

                        // Atajos especiales para el cajero
                        dashboard.CambiarFooter(" [TAB] Navegar | [ENTER] Agregar 1 al Carrito | [DEL] Vaciar Carrito | [F5] Confirmar Pedido | [ESC] Cerrar ");
                    } else if(item.Text.Contains("Pedidos")) {
                        // --- VISTA DE PEDIDOS (MONITOR DE COCINA) ---
                        var vistaPedidos = new PedidosView(app, dashboard);
                        dashboard.CargarVista(vistaPedidos);

                        // Atajos especiales para el barista/cocinero
                        dashboard.CambiarFooter(" [TAB] Navegar | [ENTER] Ver Detalles | [ESPACIO] Avanzar Estado | [F5] Refrescar | [ESC] Cerrar ");
                    } else if(item.Text.Contains("Caja")) {
                        // --- VISTA DE CAJA / COBROS ---
                        var vistaCaja = new CajaView(app, dashboard, usuarioLogueado.Username);
                        dashboard.CargarVista(vistaCaja);

                        dashboard.CambiarFooter(" [TAB] Navegar | [ENTER] Ver Factura | [F1] Cobrar Efectivo | [F2] Cobrar Tarjeta | [ESC] Cerrar ");
                    } else if(item.Text.Contains("Reportes")) {
                        // --- VISTA DE REPORTES ---
                        var vistaReportes = new ReportesView(app, dashboard);
                        dashboard.CargarVista(vistaReportes);
                        dashboard.CambiarFooter(" [TAB] Navegar | [ENTER] Exportar Reporte | [ESC] Cerrar ");
                    } else if(item.Text.Contains("Acerca de") || item.Text.Contains("Nosotros")) {
                        // Pasamos app y dashboard
                        var vistaAcercaDe = new AcercaDeView(app, dashboard);
                        dashboard.CargarVista(vistaAcercaDe);

                        dashboard.CambiarFooter(" [↑↓] Navegar Texto | [ESC] Volver al Inicio ");
                    }
                    // --- MÓDULOS EN CONSTRUCCIÓN ---
                    else {
                        var vistaTemporal = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.Black };
                        vistaTemporal.AddChild(new ZLabel($"MÓDULO DE {item.Text.ToUpper()} EN CONSTRUCCIÓN") { X = 5, Y = 5, ForegroundColor = ConsoleColor.Cyan, BackgroundColor = ConsoleColor.Black });
                        dashboard.CargarVista(vistaTemporal);
                    }
                };
            };

            // 💡 LÓGICA DEL MENÚ LATERAL
            dashboard.MenuLateral.OnItemSelected += (item) => {
                // Por ahora creamos una vista temporal, luego haremos clases reales (UsuariosView, etc.)
                var vistaTemporal = new ZPanel { Dock = ZDockMode.Fill, BackgroundColor = ConsoleColor.Black };
                vistaTemporal.AddChild(new ZLabel($"MÓDULO DE {item.Text.ToUpper()} EN CONSTRUCCIÓN") {
                    X = 5,
                    Y = 5,
                    ForegroundColor = ConsoleColor.Cyan,
                    BackgroundColor = ConsoleColor.Black
                });

                dashboard.CargarVista(vistaTemporal);
            };

            // 💡 EVENTO GLOBAL PARA LA TECLA [ESC]
            app.OnGlobalKeyPressed += (key) => {
                if(key.Key == ConsoleKey.Escape && dashboard.IsVisible) {
                    dashboard.MostrarInicio();
                    dashboard.CambiarFooter(" [TAB] Navegar | [ENTER] Seleccionar | [↑↓] Mover Menú | [ESC] Cerrar | [F10] Salir ");
                    app.FocusedControl = dashboard.MenuLateral;
                    dashboard.MenuLateral.HasFocus = true;
                }
            };

            app.RootLayout.AddChild(dashboard);
            app.RootLayout.AddChild(login);

            app.FocusedControl = login.TxtUser;
            login.TxtUser.HasFocus = true;

            app.Run();
        }
    }
}