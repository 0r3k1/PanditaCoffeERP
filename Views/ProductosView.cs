using System;
using ZFormat.Core;
using ZFormat.Components;
using PanditaCoffe.Logic;

namespace PanditaCoffe.Views {
    public class ProductosView:CrudBaseView {
        private ProductoLogic _logica = new ProductoLogic();

        public ProductosView(ZApp app, DashboardView dashboard, string rolActual)
            : base(app, dashboard, "INVENTARIO DE PRODUCTOS", new[] { "ID", "PRODUCTO", "CATEGORÍA", "PRECIO", "STOCK" }, rolActual.ToLower() == "administrador") {
            CargarDatos();
        }

        public override void CargarDatos() {
            _tabla.ClearRows();
            var productos = _logica.ObtenerProductos();
            foreach(var p in productos) {
                // Formateamos el precio para que se vea como moneda (ej. Q15.50)
                _tabla.AddRow(new[] { p.Id.ToString(), p.Nombre, p.Categoria, $"Q{p.Precio:0.00}", p.Stock.ToString() });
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
                string resultado = _logica.EliminarProducto(idInt);
                if(resultado == "OK")
                    CargarDatos();
                else
                    ZMessageBox.Show(new ZBuffer(Console.WindowWidth, Console.WindowHeight), "OPERACIÓN DENEGADA", resultado);
            }
        }

        private void AbrirFormulario(int id) {
            var form = new ProductoFormView(id, () => {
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