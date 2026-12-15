namespace veterinaria.Models
{
    public class Consulta
    {
        public int idConsulta { get; set; }
        public int idCita { get; set; }
        public string diagnostico { get; set; }
        public string observaciones { get; set; }
        public float peso { get; set; }

        public Consulta() { }

        // Para registrar una consulta nueva (sin idConsulta)
        public Consulta(int idCita, string diagnostico, string observaciones, float peso)
        {
            this.idCita = idCita;
            this.diagnostico = diagnostico;
            this.observaciones = observaciones;
            this.peso = peso;
        }

        // Para leer/cargar una consulta existente (con idConsulta)
        public Consulta(int idConsulta, int idCita, string diagnostico, string observaciones, float peso)
        {
            this.idConsulta = idConsulta;
            this.idCita = idCita;
            this.diagnostico = diagnostico;
            this.observaciones = observaciones;
            this.peso = peso;
        }
    }
}