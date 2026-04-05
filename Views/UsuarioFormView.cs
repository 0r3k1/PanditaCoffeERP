using System;
using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Controls;
using ZFormat.Core;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class UsuarioFormView:ZPanel {
        private UsuarioLogic _logica = new UsuarioLogic();
        public ZInput TxtUser { get; private set; }

        public UsuarioFormView(int idUsuarioEditar, Action onGuardadoOCancelado) {
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            bool esNuevo = (idUsuarioEditar == 0);
            string titulo = esNuevo ? "NUEVO USUARIO" : "EDITAR USUARIO";

            // Título
            AddChild(new ZLabel($"≡ {titulo} ≡") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.Black });

            // Inputs
            TxtUser = new ZInput { Label = "Usuario:     ", X = 2, Y = 5, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtPass = new ZInput { Label = "Contraseña:  ", X = 2, Y = 7, Width = 35, IsFocusable = true, IsPassword = true, BackgroundColor = ConsoleColor.Black };
            var txtRol = new ZInput { Label = "Rol (Texto): ", X = 2, Y = 9, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };

            var lblError = new ZLabel("") { X = 2, Y = 11, ForegroundColor = ConsoleColor.Red, BackgroundColor = ConsoleColor.Black };

            var btnGuardar = new ZButton { Text = "GUARDAR", X = 2, Y = 13, IsFocusable = true };
            var btnCancelar = new ZButton { Text = "CANCELAR", X = 15, Y = 13, IsFocusable = true };

            // Si es edición, cargamos los datos (Asumimos que la lógica nos da la lista y buscamos el ID)
            if(!esNuevo) {
                var usuario = _logica.ObtenerUsuarios().Find(u => u.Id == idUsuarioEditar);
                if(usuario != null) {
                    TxtUser.Value = usuario.Username;
                    txtPass.Value = usuario.Password;
                    txtRol.Value = usuario.Rol;
                }
            }

            // Acciones
            btnCancelar.OnClick += () => onGuardadoOCancelado?.Invoke();

            btnGuardar.OnClick += () => {
                Usuario u = new Usuario {
                    Id = idUsuarioEditar,
                    Username = TxtUser.Value,
                    Password = txtPass.Value,
                    Rol = string.IsNullOrWhiteSpace(txtRol.Value) ? "Cajero" : txtRol.Value
                };

                string resultado = esNuevo ? _logica.CrearUsuario(u) : _logica.ActualizarUsuario(u);

                if(resultado == "OK") {
                    onGuardadoOCancelado?.Invoke(); // Volver a la tabla
                } else {
                    lblError.Text = resultado;
                }
            };

            AddChild(TxtUser);
            AddChild(txtPass);
            AddChild(txtRol);
            AddChild(lblError);
            AddChild(btnGuardar);
            AddChild(btnCancelar);
        }
    }
}