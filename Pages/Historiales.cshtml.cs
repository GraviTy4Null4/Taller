using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Taller_Reparacion.Data;
using Taller_Reparacion.Domain;

namespace Taller_Reparacion.Pages
{
    public class HistorialesModel : PageModel
    {
        private readonly AppDbContext _context;

        public HistorialesModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string TipoBusqueda { get; set; } = "cliente";

        [BindProperty(SupportsGet = true)]
        public string? Termino { get; set; }

        public List<OrdenServicio>? Resultados { get; set; }

        public async Task OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(Termino))
                return; // sin búsqueda no se muestra tabla

            var texto = Termino.Trim();

            var query = _context.OrdenServicios
                .Include(o => o.Cliente)
                .Include(o => o.Equipo)
                .Include(o => o.TipoFalla)
                .Include(o => o.EstadoOrden)
                .AsQueryable();

            switch (TipoBusqueda)
            {
                case "equipo":
                    query = query.Where(o =>
                        o.Equipo.Tipo.Contains(texto) ||
                        o.Equipo.Marca.Contains(texto) ||
                        o.Equipo.Modelo.Contains(texto) ||
                        o.Equipo.NoSerie.Contains(texto));
                    break;

                case "id":
                    if (int.TryParse(texto.TrimStart('#'), out var id))
                        query = query.Where(o => o.Id_OrdenServicio == id);
                    else
                        query = query.Where(o => false);
                    break;

                default: // cliente
                    query = query.Where(o => o.Cliente.Nombre.Contains(texto));
                    break;
            }

            Resultados = await query
                .OrderByDescending(o => o.Fecha_recepcion)
                .ToListAsync();
        }
    }
}