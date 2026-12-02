using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class EventoOrden
    {
        [Key]
        public int Id_Evento { get; set; }
        public OrdenServicio OrdenServicio { get; set; }
        public EstadoOrden EstadoOrden { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime FechaEvento { get; set; }
    }
}
