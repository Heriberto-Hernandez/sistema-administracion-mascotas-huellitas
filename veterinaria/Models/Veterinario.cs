namespace veterinaria.Models
{
    public class Veterinario
    {
        public int idVeterinario { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string especialidad { get; set; } = string.Empty;
        public string? numCedula { get; set; }

        public Veterinario() { }

        // Para insertar un nuevo registro (el ID lo genera la BD con AUTO_INCREMENT)
        public Veterinario(
            string nombre,
            string especialidad,
            string? numCedula = null)
        {
            this.nombre = nombre;
            this.especialidad = especialidad;
            this.numCedula = numCedula;
        }

        // Para cargar un registro existente desde la BD
        public Veterinario(
            int idVeterinario,
            string nombre,
            string especialidad,
            string? numCedula = null)
        {
            this.idVeterinario = idVeterinario;
            this.nombre = nombre;
            this.especialidad = especialidad;
            this.numCedula = numCedula;
        }
    }
}