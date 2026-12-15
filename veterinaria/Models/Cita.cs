namespace veterinaria.Models
{
    public class Cita
    {
        public int idCita { get; set; }
        public int? idMascota { get; set; }
        public int? idVeterinario { get; set; }
        public DateTime? fechaHora { get; set; }
        public string? motivo { get; set; }
        public string? estado { get; set; }

        public Cita() { }

        // Para crear una cita nueva (sin IdCita)
        public Cita(
            int? idMascota = null,
            int? idVeterinario = null,
            DateTime? fechaHora = null,
            string? motivo = null,
            string? estado = null)
        {
            this.idMascota = idMascota;
            this.idVeterinario = idVeterinario;
            this.fechaHora = fechaHora;
            this.motivo = motivo;
            this.estado = estado;
        }

        // Para leer/cargar una cita existente (con IdCita)
        public Cita(
            int idCita,
            int? idMascota = null,
            int? idVeterinario = null,
            DateTime? fechaHora = null,
            string? motivo = null,
            string? estado = null)
        {
            this.idCita = idCita;
            this.idMascota = idMascota;
            this.idVeterinario = idVeterinario;
            this.fechaHora = fechaHora;
            this.motivo = motivo;
            this.estado = estado;
        }
    }
}