using System;

namespace veterinaria.Models
{
    public enum SexoMascota
    {
        Macho,
        Hembra
    }

    public class Mascota
    {
        public int id { get; set; }
        public int idPropietario { get; set; }
        public int idEspecie { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string raza { get; set; } = string.Empty;
        public DateOnly fechaNacimiento { get; set; }
        public SexoMascota sexo { get; set; }
        public float peso { get; set; }

        public string EdadTexto
        {
            get
            {
                DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);
                if (fechaNacimiento == default || fechaNacimiento > hoy)
                    return "Sin fecha";

                int anios = hoy.Year - fechaNacimiento.Year;
                if (hoy < fechaNacimiento.AddYears(anios))
                    anios--;

                return anios > 0 ? (anios == 1 ? "1 año" : $"{anios} años") : "Menos de 1 año";
            }
        }

        public Mascota() { }

        public Mascota(
            int id,
            int idPropietario = 0,
            int idEspecie = 0,
            string nombre = "",
            string raza = "",
            DateOnly fechaNacimiento = default,
            SexoMascota sexo = SexoMascota.Macho,
            float peso = 0f)
        {
            this.id = id;
            this.idPropietario = idPropietario;
            this.idEspecie = idEspecie;
            this.nombre = nombre;
            this.raza = raza;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.peso = peso;
        }

        public Mascota(
            int idPropietario = 0,
            int idEspecie = 0,
            string nombre = "",
            string raza = "",
            DateOnly fechaNacimiento = default,
            SexoMascota sexo = SexoMascota.Macho,
            float peso = 0f)
        {
            this.idPropietario = idPropietario;
            this.idEspecie = idEspecie;
            this.nombre = nombre;
            this.raza = raza;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.peso = peso;
        }
    }
}