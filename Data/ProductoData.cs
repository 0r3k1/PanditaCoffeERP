using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using ZFormat.Utils;

namespace PanditaCoffe.Data {
    public class ProductoData {
        private readonly string _filePath = "productos.json";

        public List<Producto> ObtenerTodos() {
            var productos = ZStorage.LoadJson<List<Producto>>(_filePath);

            // "Data Seeding" para productos de la cafetería
            if(productos == null || productos.Count == 0) {
                productos = new List<Producto> {
                    new Producto { Id = 1, Nombre = "Café Americano", Categoria = "Bebida", Precio = 15.50, Stock = 100 },
                    new Producto { Id = 2, Nombre = "Latte Vainilla", Categoria = "Bebida", Precio = 28.00, Stock = 50 },
                    new Producto { Id = 3, Nombre = "Cheesecake Fresa", Categoria = "Postre", Precio = 45.00, Stock = 12 },
                    new Producto { Id = 4, Nombre = "Panini de Pavo", Categoria = "Alimento", Precio = 55.00, Stock = 20 },
                    new Producto { Id = 5, Nombre = "Té Matcha", Categoria = "Bebida", Precio = 35.00, Stock = 30 }
                };
                GuardarTodos(productos);
            }
            return productos;
        }

        private void GuardarTodos(List<Producto> productos) {
            ZStorage.SaveJson(_filePath, productos);
        }

        public void Crear(Producto nuevo) {
            var productos = ObtenerTodos();
            nuevo.Id = productos.Any() ? productos.Max(p => p.Id) + 1 : 1;
            productos.Add(nuevo);
            GuardarTodos(productos);
        }

        public void Actualizar(Producto modificado) {
            var productos = ObtenerTodos();
            var index = productos.FindIndex(p => p.Id == modificado.Id);
            if(index != -1) {
                productos[index] = modificado;
                GuardarTodos(productos);
            }
        }

        public void Eliminar(int id) {
            var productos = ObtenerTodos();
            productos.RemoveAll(p => p.Id == id);
            GuardarTodos(productos);
        }
    }
}