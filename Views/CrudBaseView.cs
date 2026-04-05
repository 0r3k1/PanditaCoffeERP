using System;
using ZFormat.Core;
using ZFormat.Controls;
using ZFormat.Layouts;
using ZFormat.Components;

namespace PanditaCoffe.Views {
    public abstract class CrudBaseView:ZPanel {
        protected ZApp _app;
        protected DashboardView _dashboard;
        protected ZTable _tabla;
        protected ZInput _txtBuscar;
        protected bool _puedeEditar;

        public CrudBaseView(ZApp app, DashboardView dashboard, string tituloPantalla, string[] encabezadosTabla, bool puedeEditar) {
            _app = app;
            _dashboard = dashboard;
            _puedeEditar = puedeEditar;

            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            ConstruirInterfazBase(tituloPantalla, encabezadosTabla);
            ConfigurarAtajosTeclado();
        }

        private void ConstruirInterfazBase(string titulo, string[] encabezados) {
            AddChild(new ZLabel($"≡ {titulo} ≡") { X = 2, Y = 1, ForegroundColor = ConsoleColor.White, BackgroundColor = ConsoleColor.Black });

            _txtBuscar = new ZInput { Label = "🔍 Buscar: ", X = 2, Y = 3, Width = 40, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            _txtBuscar.OnValueChanged += (termino) => {
                _tabla.FilterTerm = termino;
            };
            AddChild(_txtBuscar);

            _tabla = new ZTable(encabezados) {
                X = 2,
                Y = 5,
                Width = 60,
                IsFocusable = true,
                HeaderColor = ConsoleColor.Cyan,
                HeaderBackColor = ConsoleColor.DarkBlue
            };

            // Al presionar Enter en una fila, llamamos al método Editar
            _tabla.OnRowSelected += (fila) => {
                if(_puedeEditar && fila != null)
                    OnEditarRegistro(fila[0]); // Mandamos el ID
            };

            AddChild(_tabla);

            _app.FocusedControl = _tabla;
            _tabla.HasFocus = true;
        }

        private void ConfigurarAtajosTeclado() {
            _app.OnGlobalKeyPressed += (key) => {
                // Reglas de seguridad y foco
                if(!_dashboard.ContenedorPrincipal.Children.Contains(this))
                    return;
                if(_app.FocusedControl == _txtBuscar && key.Key == ConsoleKey.N)
                    return;
                if(!_puedeEditar)
                    return;

                if(key.Key == ConsoleKey.N) {
                    OnCrearNuevo();
                } else if(key.Key == ConsoleKey.F2) {
                    var fila = _tabla.GetSelectedRow();
                    if(fila != null)
                        OnEditarRegistro(fila[0]);
                } else if(key.Key == ConsoleKey.Delete) {
                    var fila = _tabla.GetSelectedRow();
                    if(fila != null)
                        OnEliminarRegistro(fila[0]);
                }
            };
        }

        // 💡 MÉTODOS OBLIGATORIOS PARA LOS HIJOS
        // Cada vista hija (Usuarios, Productos) DEBERÁ decirnos cómo hacer esto:
        protected abstract void OnCrearNuevo();
        protected abstract void OnEditarRegistro(string id);
        protected abstract void OnEliminarRegistro(string id);
        public abstract void CargarDatos(); // Para llenar la _tabla
    }
}