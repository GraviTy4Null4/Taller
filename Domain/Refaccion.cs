using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class Refaccion
    {
        [Key]
        public int Id_Refaccion { get; set; }
        public string Nombre { get; set; }
        public float Precio { get; set; }
        public int Cantidad { get; set; }
        public List<RefaccionUsada> RefaccionesUsadas { get; set; }
    }
}
