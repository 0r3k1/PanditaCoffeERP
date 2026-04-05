using System;
using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Controls;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class LoginView:ZPanel {
        //public event Action<string> OnLoginSuccess;
        public event Action<Usuario> OnLoginSuccess; // Evento para avisar que el login fue exitoso

        public ZInput TxtUser { get; private set; } // Lo exponemos para darle foco inicial

        public LoginView(int parentWidth, int parentHeight) {
            int w = 42, h = 12;
            X = (parentWidth - w) / 2;
            Y = (parentHeight - h) / 2;
            Width = w;
            Height = h;
            BackgroundColor = ConsoleColor.DarkGray;
            ZIndex = 10;

            AddChild(new ZLabel("☕ PANDITA COFFE - ACCESO ☕") { X = 7, Y = 1, Width = 28, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.DarkGray });

            TxtUser = new ZInput { Label = "Usuario: ", X = 4, Y = 4, Width = 34, IsFocusable = true, BackgroundColor = ConsoleColor.DarkGray };
            var txtPass = new ZInput { Label = "Clave:   ", X = 4, Y = 6, Width = 34, IsFocusable = true, IsPassword = true, BackgroundColor = ConsoleColor.DarkGray };
            var btnIngresar = new ZButton { Text = "INGRESAR", X = 14, Y = 9, IsFocusable = true, BackgroundColor = ConsoleColor.DarkGray };

            var logica = new UsuarioLogic();

            btnIngresar.OnClick += () => {
                // LLAMAMOS A LA CAPA LÓGICA
                var usuarioValido = logica.ValidarLogin(TxtUser.Value, txtPass.Value);

                if(usuarioValido != null) {
                    OnLoginSuccess?.Invoke(usuarioValido); // Disparamos el evento
                } else {
                    btnIngresar.Text = "DATOS INCORRECTOS";
                    btnIngresar.FocusColor = ConsoleColor.Red;
                }
            };

            AddChild(TxtUser);
            AddChild(txtPass);
            AddChild(btnIngresar);
        }
    }
}