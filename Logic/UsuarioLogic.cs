using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using PanditaCoffe.Data;

namespace PanditaCoffe.Logic {
    public class UsuarioLogic {
        private UsuarioData _datos = new UsuarioData();

        public Usuario ValidarLogin(string user, string pass) {
            if(string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return null;
            return _datos.ObtenerPorCredenciales(user, pass);
        }

        public List<Usuario> ObtenerUsuarios() {
            return _datos.ObtenerTodos();
        }

        // Retorna un string con el error, o "OK" si todo salió bien
        public string CrearUsuario(Usuario nuevo) {
            if(string.IsNullOrWhiteSpace(nuevo.Username))
                return "El usuario no puede estar vacío.";
            if(string.IsNullOrWhiteSpace(nuevo.Password))
                return "La contraseña no puede estar vacía.";

            var existentes = _datos.ObtenerTodos();
            if(existentes.Any(u => u.Username.ToLower() == nuevo.Username.ToLower())) {
                return "El nombre de usuario ya existe en el sistema.";
            }

            _datos.Crear(nuevo);
            return "OK";
        }

        public string ActualizarUsuario(Usuario modificado) {
            if(string.IsNullOrWhiteSpace(modificado.Username))
                return "El usuario no puede estar vacío.";

            _datos.Actualizar(modificado);
            return "OK";
        }

        public string EliminarUsuario(int id) {
            // Regla de negocio de oro: No permitir eliminar a los creadores (IDs 1 y 2)
            if(id == 1 || id == 2) {
                return "ERROR: No puedes eliminar las cuentas maestras de Zarita o Cristobal.";
            }

            _datos.Eliminar(id);
            return "OK";
        }
    }
}