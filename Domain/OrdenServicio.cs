using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class OrdenServicio
    {
        [Key] 
        public int Id_OrdenServicio { get; set; }
        public Equipo Equipo { get; set; }
        public Cliente Cliente { get; set; }
        public TipoFalla TipoFalla { get; set; }
        public EstadoOrden EstadoOrden { get; set; }  
        public DateOnly Fecha_recepcion { get; set; }
        public String Diagnostico { get; set; }
        public float Costo_MO { get; set; }
        public List<Comprobante> Comprobantes { get; set; }
    }
}
