using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class EventoOrden
    {
        [Key]
        public int Id_Evento { get; set; }
        public int Id_OrdenServicio { get; set; }
        public OrdenServicio OrdenServicio { get; set; }
        public int Id_Estado_a { get; set; }
        public EstadoOrden Estado_a { get; set; }
        public int Id_Estado_n { get; set; }
        public EstadoOrden Estado_n { get; set; }
        public int Id_Usuario { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime FechaEvento { get; set; }
    }
}
