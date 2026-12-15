namespace veterinaria.Models
{
    public class Consulta
    {
        public int IdConsulta { get; set; }
        public int? IdCita { get; set; }
        public string? Diagnostico { get; set; }
        public string? Observaciones { get; set; }
        public float? Peso { get; set; }

        public Consulta() { }

        // Para registrar una consulta nueva (sin IdConsulta)
        public Consulta(
            int? idCita = null,
            string? diagnostico = null,
            string? observaciones = null,
            float? peso = null)
        {
            this.IdCita = idCita;
            this.Diagnostico = diagnostico;
            this.Observaciones = observaciones;
            this.Peso = peso;
        }

        // Para leer/cargar una consulta existente (con IdConsulta)
        public Consulta(
            int idConsulta,
            int? idCita = null,
            string? diagnostico = null,
            string? observaciones = null,
            float? peso = null)
        {
            this.IdConsulta = idConsulta;
            this.IdCita = idCita;
            this.Diagnostico = diagnostico;
            this.Observaciones = observaciones;
            this.Peso = peso;
        }
    }
}