namespace veterinaria.Models
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int? IdConsulta { get; set; }
        public int? IdPropietario { get; set; }
        public DateTime? Fecha { get; set; }
        public float? Total { get; set; }
        public string? EstadoPago { get; set; }

        public Factura() { }

        // Para crear una factura nueva (sin IdFactura)
        public Factura(
            int? idConsulta = null,
            int? idPropietario = null,
            DateTime? fecha = null,
            float? total = null,
            string? estadoPago = null)
        {
            this.IdConsulta = idConsulta;
            this.IdPropietario = idPropietario;
            this.Fecha = fecha;
            this.Total = total;
            this.EstadoPago = estadoPago;
        }

        // Para leer/cargar una factura existente (con IdFactura)
        public Factura(
            int idFactura,
            int? idConsulta = null,
            int? idPropietario = null,
            DateTime? fecha = null,
            float? total = null,
            string? estadoPago = null)
        {
            this.IdFactura = idFactura;
            this.IdConsulta = idConsulta;
            this.IdPropietario = idPropietario;
            this.Fecha = fecha;
            this.Total = total;
            this.EstadoPago = estadoPago;
        }
    }
}