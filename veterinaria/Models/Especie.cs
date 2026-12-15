using System;

namespace veterinaria.Models
{
    public class Especie
    {
        public int idEspecie { get; set; }
        public string nombre { get; set; } = string.Empty;

        public Especie() { }

        public Especie(int idEspecie, string nombre)
        {
            this.idEspecie = idEspecie;
            this.nombre = nombre;
        }

        public Especie(string nombre)
        {
            this.nombre = nombre;
        }
    }
}