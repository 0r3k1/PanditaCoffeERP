using System.Collections.Generic;
using System.Linq;
using PanditaCoffe.Models;
using ZFormat.Utils;

namespace PanditaCoffe.Data {
    public class PedidoData {
        private readonly string _filePath = "pedidos.json";

        public List<Pedido> ObtenerTodos() {
            var pedidos = ZStorage.LoadJson<List<Pedido>>(_filePath);
            if(pedidos == null) {
                pedidos = new List<Pedido>();
                GuardarTodos(pedidos);
            }
            return pedidos;
        }

        private void GuardarTodos(List<Pedido> pedidos) {
            ZStorage.SaveJson(_filePath, pedidos);
        }

        public void Crear(Pedido nuevo) {
            var pedidos = ObtenerTodos();
            nuevo.Id = pedidos.Any() ? pedidos.Max(p => p.Id) + 1 : 1;
            pedidos.Add(nuevo);
            GuardarTodos(pedidos);
        }

        public void Actualizar(Pedido modificado) {
            var pedidos = ObtenerTodos();
            var index = pedidos.FindIndex(p => p.Id == modificado.Id);
            if(index != -1) {
                pedidos[index] = modificado;
                GuardarTodos(pedidos);
            }
        }
    }
}