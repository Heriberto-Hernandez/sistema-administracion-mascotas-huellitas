using System;

namespace veterinaria.Models
{
    public class Cita
    {
        public int idCita { get; set; }
        public int idMascota { get; set; }
        public int idVeterinario { get; set; }
        public DateTime fechaHora { get; set; }
        public string motivo { get; set; }
        public string estado { get; set; }

        public Cita() { }

        // Para crear una cita nueva (sin idCita)
        public Cita(int idMascota, int idVeterinario, DateTime fechaHora, string motivo, string estado)
        {
            this.idMascota = idMascota;
            this.idVeterinario = idVeterinario;
            this.fechaHora = fechaHora;
            this.motivo = motivo;
            this.estado = estado;
        }

        // Para leer/cargar una cita existente (con idCita)
        public Cita(int idCita, int idMascota, int idVeterinario, DateTime fechaHora, string motivo, string estado)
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