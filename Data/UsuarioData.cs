using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using ZFormat.Utils;

namespace PanditaCoffe.Data {
    public class UsuarioData {
        private readonly string _filePath = "usuarios.json";

        public List<Usuario> ObtenerTodos() {
            // Usamos ZStorage para leer
            var usuarios = ZStorage.LoadJson<List<Usuario>>(_filePath);

            // "Data Seeding": Si no existe el archivo o está vacío, creamos los datos iniciales
            if(usuarios == null || usuarios.Count == 0) {
                usuarios = new List<Usuario> {
                    new Usuario { Id = 1, Username = "Zarita", Password = "Pandita.3012", Rol = "Administrador" },
                    new Usuario { Id = 2, Username = "Cristobal", Password = "PanditaFeliz.1994", Rol = "Administrador" },
                    new Usuario { Id = 3, Username = "cajero1", Password = "123", Rol = "Cajero" },
                    new Usuario { Id = 4, Username = "mesero_juan", Password = "123", Rol = "Mesero" },
                    new Usuario { Id = 5, Username = "auditor", Password = "123", Rol = "Solo Lectura" }
                };
                GuardarTodos(usuarios); // Guardamos para que el .json se cree físicamente
            }
            return usuarios;
        }

        private void GuardarTodos(List<Usuario> usuarios) {
            ZStorage.SaveJson(_filePath, usuarios);
        }

        public Usuario ObtenerPorCredenciales(string user, string pass) {
            var usuarios = ObtenerTodos();
            return usuarios.FirstOrDefault(u => u.Username.ToLower() == user.ToLower() && u.Password == pass);
        }

        public void Crear(Usuario nuevoUsuario) {
            var usuarios = ObtenerTodos();
            // Calculamos el siguiente ID autoincrementable
            nuevoUsuario.Id = usuarios.Any() ? usuarios.Max(u => u.Id) + 1 : 1;
            usuarios.Add(nuevoUsuario);
            GuardarTodos(usuarios);
        }

        public void Actualizar(Usuario usuarioActualizado) {
            var usuarios = ObtenerTodos();
            var index = usuarios.FindIndex(u => u.Id == usuarioActualizado.Id);
            if(index != -1) {
                usuarios[index] = usuarioActualizado;
                GuardarTodos(usuarios);
            }
        }

        public void Eliminar(int id) {
            var usuarios = ObtenerTodos();
            usuarios.RemoveAll(u => u.Id == id);
            GuardarTodos(usuarios);
        }
    }
}