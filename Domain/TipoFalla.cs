using System.ComponentModel.DataAnnotations;

namespace Taller_Reparacion.Domain
{
    public class TipoFalla
    {
        [Key] 
        public int Id_TipoFalla { get; set; }
        public String Nombre { get; set; }
        public List<OrdenServicio> OrdenesServicio { get; set; }    
    }
}
