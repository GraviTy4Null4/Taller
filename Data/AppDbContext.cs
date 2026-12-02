using Microsoft.EntityFrameworkCore;
using Taller_Reparacion.Domain;

namespace Taller_Reparacion.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Comprobante> Comprobantes { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<EstadoOrden> EstadoOrdenes { get; set; }
        public DbSet<OrdenServicio> OrdenServicios { get; set; }
        public DbSet<RefaccionUsada> RefaccionesUsadas { get; set; }
        public DbSet<TipoFalla> TipoFallas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Refaccion> Refacciones { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<EventoOrden> EventosOrdenes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OrdenServicio>()
                .HasOne(o => o.Equipo)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenServicio>()
                .HasOne(o => o.Cliente)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenServicio>()
                .HasOne(o => o.TipoFalla)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenServicio>()
                .HasOne(o => o.EstadoOrden)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}