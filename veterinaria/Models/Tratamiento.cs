namespace veterinaria.Models
{
    public class Tratamiento
    {
        public int idTratamiento { get; set; }
        public int idConsulta { get; set; }
        public int idMedicamento { get; set; }
        public string dosis { get; set; }
        public string duracion { get; set; }

        public Tratamiento() { }

        // Para crear un tratamiento nuevo (sin idTratamiento)
        public Tratamiento(int idConsulta, int idMedicamento, string dosis, string duracion)
        {
            this.idConsulta = idConsulta;
            this.idMedicamento = idMedicamento;
            this.dosis = dosis;
            this.duracion = duracion;
        }

        // Para leer/cargar un tratamiento existente (con idTratamiento)
        public Tratamiento(int idTratamiento, int idConsulta, int idMedicamento, string dosis, string duracion)
        {
            this.idTratamiento = idTratamiento;
            this.idConsulta = idConsulta;
            this.idMedicamento = idMedicamento;
            this.dosis = dosis;
            this.duracion = duracion;
        }
    }
}