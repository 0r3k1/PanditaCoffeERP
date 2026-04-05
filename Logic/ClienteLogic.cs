using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using PanditaCoffe.Data;

namespace PanditaCoffe.Logic {
    public class ClienteLogic {
        private ClienteData _datos = new ClienteData();

        public List<Cliente> ObtenerClientes() {
            return _datos.ObtenerTodos();
        }

        public string CrearCliente(Cliente nuevo) {
            if(string.IsNullOrWhiteSpace(nuevo.Nombre))
                return "ERROR: El nombre del cliente es obligatorio.";

            // Regla de autocompletado
            if(string.IsNullOrWhiteSpace(nuevo.Nombre))
                nuevo.Nombre = "Consumidor Final";
            if(string.IsNullOrWhiteSpace(nuevo.Nit))
                nuevo.Nit = "C/F";
            if(string.IsNullOrWhiteSpace(nuevo.Telefono))
                nuevo.Telefono = "N/A";
            if(string.IsNullOrWhiteSpace(nuevo.Direccion))
                nuevo.Direccion = "N/A";

            _datos.Crear(nuevo);
            return "OK";
        }

        public string ActualizarCliente(Cliente modificado) {
            if(string.IsNullOrWhiteSpace(modificado.Nombre))
                return "ERROR: El nombre del cliente es obligatorio.";

            if(string.IsNullOrWhiteSpace(modificado.Nit))
                modificado.Nit = "C/F";

            _datos.Actualizar(modificado);
            return "OK";
        }

        public string EliminarCliente(int id) {
            if(id == 1) {
                return "ERROR: No puedes eliminar al 'Consumidor Final' del sistema.";
            }

            _datos.Eliminar(id);
            return "OK";
        }
    }
}