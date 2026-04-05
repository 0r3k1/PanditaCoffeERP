namespace PanditaCoffe.Models {
    public class Producto {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; } // Ej: Bebidas, Postres, Alimentos
        public double Precio { get; set; }
        public int Stock { get; set; }
    }
}