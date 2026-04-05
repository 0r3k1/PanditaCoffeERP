using System;
using ZFormat.Core;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    // 💡 Heredamos de CrudBaseView
    public class UsuariosView:CrudBaseView {
        private UsuarioLogic _logica = new UsuarioLogic();

        public UsuariosView(ZApp app, DashboardView dashboard, string rolActual)
            // Llamamos al constructor del padre pasándole los datos específicos
            : base(app, dashboard, "GESTIÓN DE USUARIOS", new[] { "ID", "USUARIO", "ROL" }, rolActual.ToLower() == "administrador") {
            CargarDatos();
        }

        public override void CargarDatos() {
            _tabla.ClearRows();
            var usuarios = _logica.ObtenerUsuarios();
            foreach(var u in usuarios) {
                _tabla.AddRow(new[] { u.Id.ToString(), u.Username, u.Rol });
            }
        }

        protected override void OnCrearNuevo() {
            AbrirFormulario(0);
        }

        protected override void OnEditarRegistro(string id) {
            if(int.TryParse(id, out int idInt))
                AbrirFormulario(idInt);
        }

        protected override void OnEliminarRegistro(string id) {
            if(int.TryParse(id, out int idInt)) {
                string resultado = _logica.EliminarUsuario(idInt);
                if(resultado == "OK")
                    CargarDatos();
                // else Mostrar mensaje de error
            }
        }

        private void AbrirFormulario(int id) {
            var form = new UsuarioFormView(id, () => {
                _dashboard.CargarVista(this);
                CargarDatos();
                _app.FocusedControl = _tabla;
                _tabla.HasFocus = true;
            });
            _dashboard.CargarVista(form);
            _app.FocusedControl = form.TxtUser;
            form.TxtUser.HasFocus = true;
        }
    }
}