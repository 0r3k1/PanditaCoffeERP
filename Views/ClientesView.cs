using System;
using ZFormat.Core;
using ZFormat.Components;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    public class ClientesView:CrudBaseView {
        private ClienteLogic _logica = new ClienteLogic();

        public ClientesView(ZApp app, DashboardView dashboard, string rolActual)
            : base(app, dashboard, "DIRECTORIO DE CLIENTES", new[] { "ID", "NOMBRE", "NIT", "TELÉFONO" }, rolActual.ToLower() == "administrador") {
            CargarDatos();
        }

        public override void CargarDatos() {
            _tabla.ClearRows();
            var clientes = _logica.ObtenerClientes();
            foreach(var c in clientes) {
                _tabla.AddRow(new[] { c.Id.ToString(), c.Nombre, c.Nit, c.Telefono });
            }
        }

        protected override void OnCrearNuevo() => AbrirFormulario(0);

        protected override void OnEditarRegistro(string id) {
            if(int.TryParse(id, out int idInt))
                AbrirFormulario(idInt);
        }

        protected override void OnEliminarRegistro(string id) {
            if(int.TryParse(id, out int idInt)) {
                string resultado = _logica.EliminarCliente(idInt);
                if(resultado == "OK")
                    CargarDatos();
                else
                    ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "ACCIÓN RECHAZADA", resultado);
            }
        }

        private void AbrirFormulario(int id) {
            var form = new ClienteFormView(id, () => {
                _dashboard.CargarVista(this);
                CargarDatos();
                _app.FocusedControl = _tabla;
                _tabla.HasFocus = true;
            });
            _dashboard.CargarVista(form);
            _app.FocusedControl = form.TxtNombre;
            form.TxtNombre.HasFocus = true;
        }
    }
}