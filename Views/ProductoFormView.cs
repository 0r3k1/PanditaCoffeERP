using System;
using PanditaCoffe.Logic;
using PanditaCoffe.Models;
using ZFormat.Controls;
using ZFormat.Core;
using ZFormat.Layouts;

namespace PanditaCoffe.Views {
    public class ProductoFormView:ZPanel {
        private ProductoLogic _logica = new ProductoLogic();
        public ZInput TxtNombre { get; private set; }

        public ProductoFormView(int idProductoEditar, Action onGuardadoOCancelado) {
            Dock = ZDockMode.Fill;
            BackgroundColor = ConsoleColor.Black;

            bool esNuevo = (idProductoEditar == 0);
            string titulo = esNuevo ? "NUEVO PRODUCTO" : "EDITAR PRODUCTO";

            AddChild(new ZLabel($"≡ {titulo} ≡") { X = 2, Y = 2, ForegroundColor = ConsoleColor.Yellow, BackgroundColor = ConsoleColor.Black });

            TxtNombre = new ZInput { Label = "Nombre:    ", X = 2, Y = 5, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtCat = new ZInput { Label = "Categoría: ", X = 2, Y = 7, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtPrecio = new ZInput { Label = "Precio Q:  ", X = 2, Y = 9, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };
            var txtStock = new ZInput { Label = "Stock:     ", X = 2, Y = 11, Width = 35, IsFocusable = true, BackgroundColor = ConsoleColor.Black };

            var lblError = new ZLabel("") { X = 2, Y = 13, ForegroundColor = ConsoleColor.Red, BackgroundColor = ConsoleColor.Black };

            var btnGuardar = new ZButton { Text = "GUARDAR", X = 2, Y = 15, IsFocusable = true };
            var btnCancelar = new ZButton { Text = "CANCELAR", X = 15, Y = 15, IsFocusable = true };

            if(!esNuevo) {
                var producto = _logica.ObtenerProductos().Find(p => p.Id == idProductoEditar);
                if(producto != null) {
                    TxtNombre.Value = producto.Nombre;
                    txtCat.Value = producto.Categoria;
                    txtPrecio.Value = producto.Precio.ToString();
                    txtStock.Value = producto.Stock.ToString();
                }
            }

            btnCancelar.OnClick += () => onGuardadoOCancelado?.Invoke();

            btnGuardar.OnClick += () => {
                // Validación para evitar que el sistema falle si escriben letras en lugar de números
                if(!double.TryParse(txtPrecio.Value, out double precioConvertido)) {
                    lblError.Text = "ERROR: El precio debe ser un número válido.";
                    return;
                }
                if(!int.TryParse(txtStock.Value, out int stockConvertido)) {
                    lblError.Text = "ERROR: El stock debe ser un número entero.";
                    return;
                }

                Producto p = new Producto {
                    Id = idProductoEditar,
                    Nombre = TxtNombre.Value,
                    Categoria = txtCat.Value,
                    Precio = precioConvertido,
                    Stock = stockConvertido
                };

                string resultado = esNuevo ? _logica.CrearProducto(p) : _logica.ActualizarProducto(p);

                if(resultado == "OK")
                    onGuardadoOCancelado?.Invoke();
                else
                    lblError.Text = resultado;
            };

            AddChild(TxtNombre);
            AddChild(txtCat);
            AddChild(txtPrecio);
            AddChild(txtStock);
            AddChild(lblError);
            AddChild(btnGuardar);
            AddChild(btnCancelar);
        }
    }
}