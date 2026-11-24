using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class EstadoOrden
    {
        [Key]
        public int Id_EstadoOrden { get; set; }
        public string Nombre { get; set; }
        public List<OrdenServicio> OrdenesServicio { get; set; }
        public List<EventoOrden> EventosOrden { get; set; }
    }
}
