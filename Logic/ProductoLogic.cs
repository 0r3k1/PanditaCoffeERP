using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using PanditaCoffe.Data;

namespace PanditaCoffe.Logic {
    public class ProductoLogic {
        private ProductoData _datos = new ProductoData();

        public List<Producto> ObtenerProductos() {
            return _datos.ObtenerTodos();
        }

        public string CrearProducto(Producto nuevo) {
            if(string.IsNullOrWhiteSpace(nuevo.Nombre))
                return "ERROR: El nombre no puede estar vacío.";
            if(string.IsNullOrWhiteSpace(nuevo.Categoria))
                return "ERROR: Debes asignar una categoría.";
            if(nuevo.Precio <= 0)
                return "ERROR: El precio debe ser mayor a cero.";
            if(nuevo.Stock < 0)
                return "ERROR: El stock no puede ser negativo.";

            var existentes = _datos.ObtenerTodos();
            if(existentes.Any(p => p.Nombre.ToLower() == nuevo.Nombre.ToLower())) {
                return "ERROR: Ya existe un producto con ese nombre.";
            }

            _datos.Crear(nuevo);
            return "OK";
        }

        public string ActualizarProducto(Producto modificado) {
            if(string.IsNullOrWhiteSpace(modificado.Nombre))
                return "ERROR: El nombre no puede estar vacío.";
            if(modificado.Precio <= 0)
                return "ERROR: El precio debe ser mayor a cero.";
            if(modificado.Stock < 0)
                return "ERROR: El stock no puede ser negativo.";

            _datos.Actualizar(modificado);
            return "OK";
        }

        public string EliminarProducto(int id) {
            var producto = _datos.ObtenerTodos().FirstOrDefault(p => p.Id == id);
            if(producto != null && producto.Stock > 0) {
                return "ERROR: No puedes eliminar un producto que aún tiene stock. Ajusta el stock a 0 primero.";
            }

            _datos.Eliminar(id);
            return "OK";
        }
    }
}