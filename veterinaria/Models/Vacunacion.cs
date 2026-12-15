namespace veterinaria.Models
{
    public class Vacunacion
    {
        public int idVacunacion { get; set; }
        public int? idMascota { get; set; }
        public int? idVacuna { get; set; }
        public int? idVeterinario { get; set; }
        public DateTime? fechaAplicacion { get; set; }
        public DateTime? proximaDosis { get; set; }

        public Vacunacion() { }

        // Para registrar una vacunación nueva (sin IdVacunacion)
        public Vacunacion(
            int? idMascota = null,
            int? idVacuna = null,
            int? idVeterinario = null,
            DateTime? fechaAplicacion = null,
            DateTime? proximaDosis = null)
        {
            this.idMascota = idMascota;
            this.idVacuna = idVacuna;
            this.idVeterinario = idVeterinario;
            this.fechaAplicacion = fechaAplicacion;
            this.proximaDosis = proximaDosis;
        }

        // Para leer/cargar una vacunación existente (con IdVacunacion)
        public Vacunacion(
            int idVacunacion,
            int? idMascota = null,
            int? idVacuna = null,
            int? idVeterinario = null,
            DateTime? fechaAplicacion = null,
            DateTime? proximaDosis = null)
        {
            this.idVacunacion = idVacunacion;
            this.idMascota = idMascota;
            this.idVacuna = idVacuna;
            this.idVeterinario = idVeterinario;
            this.fechaAplicacion = fechaAplicacion;
            this.proximaDosis = proximaDosis;
        }
    }
}