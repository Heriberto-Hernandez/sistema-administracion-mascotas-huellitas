using System;
using System.Collections.Generic;
using System.Text;

namespace veterinaria.Models
{
    public class Especie
    {
        private int idEspecie { get; set; }
        private string nombre { get; set; } = string.Empty;

        public Especie() { }
        public Especie(
            int idEspecie,
            string nombre)
        {
            this.idEspecie = idEspecie;
            this.nombre = nombre;
        }
        public Especie(
            string nombre)
        {
            this.nombre = nombre;
        }
    }
}
