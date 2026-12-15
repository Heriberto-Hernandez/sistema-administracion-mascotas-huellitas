namespace veterinaria.Models
{
    public class Medicamento
    {
        public int IdMedicamento { get; set; }
        public string? Nombre { get; set; }
        public string? Presentacion { get; set; }
        public int? Stock { get; set; }

        public Medicamento() { }

        // Para crear un medicamento nuevo (sin IdMedicamento)
        public Medicamento(
            string? nombre = null,
            string? presentacion = null,
            int? stock = null)
        {
            this.Nombre = nombre;
            this.Presentacion = presentacion;
            this.Stock = stock;
        }

        // Para leer/cargar un medicamento existente (con IdMedicamento)
        public Medicamento(
            int idMedicamento,
            string? nombre = null,
            string? presentacion = null,
            int? stock = null)
        {
            this.IdMedicamento = idMedicamento;
            this.Nombre = nombre;
            this.Presentacion = presentacion;
            this.Stock = stock;
        }
    }
}