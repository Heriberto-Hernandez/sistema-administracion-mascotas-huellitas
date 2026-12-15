namespace veterinaria.Models
{
    public class Tratamiento
    {
        public int IdTratamiento { get; set; }
        public int? IdConsulta { get; set; }
        public int? IdMedicamento { get; set; }
        public string? Dosis { get; set; }
        public string? Duracion { get; set; }

        public Tratamiento() { }

        // Para crear un tratamiento nuevo (sin IdTratamiento)
        public Tratamiento(
            int? idConsulta = null,
            int? idMedicamento = null,
            string? dosis = null,
            string? duracion = null)
        {
            this.IdConsulta = idConsulta;
            this.IdMedicamento = idMedicamento;
            this.Dosis = dosis;
            this.Duracion = duracion;
        }

        // Para leer/cargar un tratamiento existente (con IdTratamiento)
        public Tratamiento(
            int idTratamiento,
            int? idConsulta = null,
            int? idMedicamento = null,
            string? dosis = null,
            string? duracion = null)
        {
            this.IdTratamiento = idTratamiento;
            this.IdConsulta = idConsulta;
            this.IdMedicamento = idMedicamento;
            this.Dosis = dosis;
            this.Duracion = duracion;
        }
    }
}