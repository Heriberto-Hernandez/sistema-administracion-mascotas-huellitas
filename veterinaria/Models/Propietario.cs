using System;

namespace veterinaria.Models
{
    public class Propietario
    {
        public int idPropietario { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string telefono { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string direccion { get; set; } = string.Empty;

        public Propietario() { }

        public Propietario(
            int idPropietario,
            string nombre = "",
            string telefono = "",
            string email = "",
            string direccion = "")
        {
            this.idPropietario = idPropietario;
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
            this.direccion = direccion;
        }
    }
}