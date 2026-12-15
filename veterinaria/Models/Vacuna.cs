using System;

namespace veterinaria.Models
{
    public class Vacuna
    {
        public int idVacuna { get; set; }
        public string nombre { get; set; }
        public string enfermedad { get; set; }

        public Vacuna() { }

        // Para registrar una vacuna nueva (sin idVacuna)
        public Vacuna(string nombre, string enfermedad)
        {
            this.nombre = nombre;
            this.enfermedad = enfermedad;
        }

        // Para leer/cargar una vacuna existente (con idVacuna)
        public Vacuna(int idVacuna, string nombre, string enfermedad)
        {
            this.idVacuna = idVacuna;
            this.nombre = nombre;
            this.enfermedad = enfermedad;
        }
    }
}