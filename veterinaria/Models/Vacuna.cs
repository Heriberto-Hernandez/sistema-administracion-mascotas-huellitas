using System;
using System.Collections.Generic;
using System.Text;

namespace veterinaria.Models
{
    public class Vacuna
    {
        public int IdVacuna { get; set; }
        public string? Nombre { get; set; }
        public string? Enfermedad { get; set; }

        public Vacuna() { }

        public Vacuna(
            int idVacuna,
            string? nombre = null,
            string? enfermedad = null)
        {
            IdVacuna = idVacuna;
            Nombre = nombre;
            Enfermedad = enfermedad;
        }
    }
}
