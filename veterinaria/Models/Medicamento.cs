namespace veterinaria.Models
{
    public class Medicamento
    {
        public int idMedicamento { get; set; }
        public string nombre { get; set; }
        public string presentacion { get; set; }
        public int stock { get; set; }

        public Medicamento() { }

        // Para crear un medicamento nuevo (sin idMedicamento)
        public Medicamento(string nombre, string presentacion, int stock)
        {
            this.nombre = nombre;
            this.presentacion = presentacion;
            this.stock = stock;
        }

        // Para leer/cargar un medicamento existente (con idMedicamento)
        public Medicamento(int idMedicamento, string nombre, string presentacion, int stock)
        {
            this.idMedicamento = idMedicamento;
            this.nombre = nombre;
            this.presentacion = presentacion;
            this.stock = stock;
        }
    }
}