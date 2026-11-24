using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class Rol
    {
        [Key]
        public int Id_Rol { get; set; }
        public string Nombre { get; set; }
        public List<Usuario> Usuarios { get; set; }
    }
}
