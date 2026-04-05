namespace PanditaCoffe.Models {
    public class Cliente {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Nit { get; set; } // Identificador para facturación
        public string Direccion { get; set; }
    }
}