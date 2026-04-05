using System;
using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Controls;
using ZFormat.Core;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class ClienteFormView:ZPanel {
        private ClienteLogic _logica = new ClienteLogic();
        public ZInput TxtNombre { get; private set; }

        public ClienteFormView(int idClienteEditar, Action onGuardadoOCancelado) {
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            bool esNuevo = (idClienteEditar == 0);
            string titulo = esNuevo ? "NUEVO CLIENTE" : "EDITAR CLIENTE";

            AddChild(new ZLabel($"≡ {titulo} ≡") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.Black });

            TxtNombre = new ZInput { Label = "Nombre:    ", X = 2, Y = 5, Width = 40, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtNit = new ZInput { Label = "NIT (C/F): ", X = 2, Y = 7, Width = 40, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtTel = new ZInput { Label = "Teléfono:  ", X = 2, Y = 9, Width = 40, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtDir = new ZInput { Label = "Dirección: ", X = 2, Y = 11, Width = 40, IsFocusable = true, BackgroundColor = ConsoleColor.Black };

            var lblError = new ZLabel("") { X = 2, Y = 13, ForegroundColor = ConsoleColor.Red, BackgroundColor = ConsoleColor.Black };

            var btnGuardar = new ZButton { Text = "GUARDAR", X = 2, Y = 15, IsFocusable = true };
            var btnCancelar = new ZButton { Text = "CANCELAR", X = 15, Y = 15, IsFocusable = true };

            if(!esNuevo) {
                var cliente = _logica.ObtenerClientes().Find(c => c.Id == idClienteEditar);
                if(cliente != null) {
                    TxtNombre.Value = cliente.Nombre;
                    txtNit.Value = cliente.Nit;
                    txtTel.Value = cliente.Telefono;
                    txtDir.Value = cliente.Direccion;
                }
            }

            btnCancelar.OnClick += () => onGuardadoOCancelado?.Invoke();

            btnGuardar.OnClick += () => {
                Cliente c = new Cliente {
                    Id = idClienteEditar,
                    Nombre = TxtNombre.Value,
                    Nit = txtNit.Value,
                    Telefono = txtTel.Value,
                    Direccion = txtDir.Value
                };

                string resultado = esNuevo ? _logica.CrearCliente(c) : _logica.ActualizarCliente(c);

                if(resultado == "OK")
                    onGuardadoOCancelado?.Invoke();
                else
                    lblError.Text = resultado;
            };

            AddChild(TxtNombre);
            AddChild(txtNit);
            AddChild(txtTel);
            AddChild(txtDir);
            AddChild(lblError);
            AddChild(btnGuardar);
            AddChild(btnCancelar);
        }
    }
}