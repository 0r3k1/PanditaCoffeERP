using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using ZFormat.Utils;

namespace PanditaCoffe.Data {
    public class ClienteData {
        private readonly string _filePath = "clientes.json";

        public List<Cliente> ObtenerTodos() {
            var clientes = ZStorage.LoadJson<List<Cliente>>(_filePath);

            // Siembra de datos: El cliente genérico por defecto
            if(clientes == null || clientes.Count == 0) {
                clientes = new List<Cliente> {
                    new Cliente { Id = 1, Nombre = "Consumidor Final", Telefono = "N/A", Nit = "C/F", Direccion = "Ciudad" },
                    new Cliente { Id = 2, Nombre = "Juan Pérez", Telefono = "5555-1234", Nit = "123456-7", Direccion = "Zona 1" }
                };
                GuardarTodos(clientes);
            }
            return clientes;
        }

        private void GuardarTodos(List<Cliente> clientes) {
            ZStorage.SaveJson(_filePath, clientes);
        }

        public void Crear(Cliente nuevo) {
            var clientes = ObtenerTodos();
            nuevo.Id = clientes.Any() ? clientes.Max(c => c.Id) + 1 : 1;
            clientes.Add(nuevo);
            GuardarTodos(clientes);
        }

        public void Actualizar(Cliente modificado) {
            var clientes = ObtenerTodos();
            var index = clientes.FindIndex(c => c.Id == modificado.Id);
            if(index != -1) {
                clientes[index] = modificado;
                GuardarTodos(clientes);
            }
        }

        public void Eliminar(int id) {
            var clientes = ObtenerTodos();
            clientes.RemoveAll(c => c.Id == id);
            GuardarTodos(clientes);
        }
    }
}