using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taller_Reparacion.Migrations
{
    /// <inheritdoc />
    public partial class inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id_Cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    telefono = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id_Cliente);
                });

            migrationBuilder.CreateTable(
                name: "EstadoOrdenes",
                columns: table => new
                {
                    Id_EstadoOrden = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoOrdenes", x => x.Id_EstadoOrden);
                });

            migrationBuilder.CreateTable(
                name: "Refacciones",
                columns: table => new
                {
                    Id_Refaccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<float>(type: "real", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Refacciones", x => x.Id_Refaccion);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id_Rol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id_Rol);
                });

            migrationBuilder.CreateTable(
                name: "TipoFallas",
                columns: table => new
                {
                    Id_TipoFalla = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoFallas", x => x.Id_TipoFalla);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id_Equipo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId_Cliente = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoSerie = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id_Equipo);
                    table.ForeignKey(
                        name: "FK_Equipos_Clientes_ClienteId_Cliente",
                        column: x => x.ClienteId_Cliente,
                        principalTable: "Clientes",
                        principalColumn: "Id_Cliente",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id_Usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre_usuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contraseña = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId_Rol = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id_Usuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId_Rol",
                        column: x => x.RolId_Rol,
                        principalTable: "Roles",
                        principalColumn: "Id_Rol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenServicios",
                columns: table => new
                {
                    Id_OrdenServicio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipoId_Equipo = table.Column<int>(type: "int", nullable: false),
                    ClienteId_Cliente = table.Column<int>(type: "int", nullable: false),
                    TipoFallaId_TipoFalla = table.Column<int>(type: "int", nullable: false),
                    EstadoOrdenId_EstadoOrden = table.Column<int>(type: "int", nullable: false),
                    Fecha_recepcion = table.Column<DateOnly>(type: "date", nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Costo_MO = table.Column<float>(type: "real", nullable: false),
                    EquipoId_Equipo1 = table.Column<int>(type: "int", nullable: true),
                    EstadoOrdenId_EstadoOrden1 = table.Column<int>(type: "int", nullable: true),
                    TipoFallaId_TipoFalla1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenServicios", x => x.Id_OrdenServicio);
                    table.ForeignKey(
                        name: "FK_OrdenServicios_Clientes_ClienteId_Cliente",
                        column: x => x.ClienteId_Cliente,
                        principalTable: "Clientes",
                        principalColumn: "Id_Cliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenServicios_Equipos_EquipoId_Equipo",
                        column: x => x.EquipoId_Equipo,
                        principalTable: "Equipos",
                        principalColumn: "Id_Equipo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenServicios_Equipos_EquipoId_Equipo1",
                        column: x => x.EquipoId_Equipo1,
                        principalTable: "Equipos",
                        principalColumn: "Id_Equipo");
                    table.ForeignKey(
                        name: "FK_OrdenServicios_EstadoOrdenes_EstadoOrdenId_EstadoOrden",
                        column: x => x.EstadoOrdenId_EstadoOrden,
                        principalTable: "EstadoOrdenes",
                        principalColumn: "Id_EstadoOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenServicios_EstadoOrdenes_EstadoOrdenId_EstadoOrden1",
                        column: x => x.EstadoOrdenId_EstadoOrden1,
                        principalTable: "EstadoOrdenes",
                        principalColumn: "Id_EstadoOrden");
                    table.ForeignKey(
                        name: "FK_OrdenServicios_TipoFallas_TipoFallaId_TipoFalla",
                        column: x => x.TipoFallaId_TipoFalla,
                        principalTable: "TipoFallas",
                        principalColumn: "Id_TipoFalla",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenServicios_TipoFallas_TipoFallaId_TipoFalla1",
                        column: x => x.TipoFallaId_TipoFalla1,
                        principalTable: "TipoFallas",
                        principalColumn: "Id_TipoFalla");
                });

            migrationBuilder.CreateTable(
                name: "Comprobantes",
                columns: table => new
                {
                    Id_Comprobante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenServicioId_OrdenServicio = table.Column<int>(type: "int", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Formato = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comprobantes", x => x.Id_Comprobante);
                    table.ForeignKey(
                        name: "FK_Comprobantes_OrdenServicios_OrdenServicioId_OrdenServicio",
                        column: x => x.OrdenServicioId_OrdenServicio,
                        principalTable: "OrdenServicios",
                        principalColumn: "Id_OrdenServicio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventosOrdenes",
                columns: table => new
                {
                    Id_Evento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenServicioId_OrdenServicio = table.Column<int>(type: "int", nullable: false),
                    EstadoOrdenId_EstadoOrden = table.Column<int>(type: "int", nullable: false),
                    UsuarioId_Usuario = table.Column<int>(type: "int", nullable: false),
                    FechaEvento = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosOrdenes", x => x.Id_Evento);
                    table.ForeignKey(
                        name: "FK_EventosOrdenes_EstadoOrdenes_EstadoOrdenId_EstadoOrden",
                        column: x => x.EstadoOrdenId_EstadoOrden,
                        principalTable: "EstadoOrdenes",
                        principalColumn: "Id_EstadoOrden",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventosOrdenes_OrdenServicios_OrdenServicioId_OrdenServicio",
                        column: x => x.OrdenServicioId_OrdenServicio,
                        principalTable: "OrdenServicios",
                        principalColumn: "Id_OrdenServicio",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventosOrdenes_Usuarios_UsuarioId_Usuario",
                        column: x => x.UsuarioId_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "Id_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefaccionesUsadas",
                columns: table => new
                {
                    Id_Refaccion_Usada = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Refaccion = table.Column<int>(type: "int", nullable: false),
                    RefaccionId_Refaccion = table.Column<int>(type: "int", nullable: false),
                    OrdenServicioId_OrdenServicio = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Costo = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefaccionesUsadas", x => x.Id_Refaccion_Usada);
                    table.ForeignKey(
                        name: "FK_RefaccionesUsadas_OrdenServicios_OrdenServicioId_OrdenServicio",
                        column: x => x.OrdenServicioId_OrdenServicio,
                        principalTable: "OrdenServicios",
                        principalColumn: "Id_OrdenServicio",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RefaccionesUsadas_Refacciones_RefaccionId_Refaccion",
                        column: x => x.RefaccionId_Refaccion,
                        principalTable: "Refacciones",
                        principalColumn: "Id_Refaccion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comprobantes_OrdenServicioId_OrdenServicio",
                table: "Comprobantes",
                column: "OrdenServicioId_OrdenServicio");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_ClienteId_Cliente",
                table: "Equipos",
                column: "ClienteId_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_EventosOrdenes_EstadoOrdenId_EstadoOrden",
                table: "EventosOrdenes",
                column: "EstadoOrdenId_EstadoOrden");

            migrationBuilder.CreateIndex(
                name: "IX_EventosOrdenes_OrdenServicioId_OrdenServicio",
                table: "EventosOrdenes",
                column: "OrdenServicioId_OrdenServicio");

            migrationBuilder.CreateIndex(
                name: "IX_EventosOrdenes_UsuarioId_Usuario",
                table: "EventosOrdenes",
                column: "UsuarioId_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_ClienteId_Cliente",
                table: "OrdenServicios",
                column: "ClienteId_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_EquipoId_Equipo",
                table: "OrdenServicios",
                column: "EquipoId_Equipo");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_EquipoId_Equipo1",
                table: "OrdenServicios",
                column: "EquipoId_Equipo1");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_EstadoOrdenId_EstadoOrden",
                table: "OrdenServicios",
                column: "EstadoOrdenId_EstadoOrden");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_EstadoOrdenId_EstadoOrden1",
                table: "OrdenServicios",
                column: "EstadoOrdenId_EstadoOrden1");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_TipoFallaId_TipoFalla",
                table: "OrdenServicios",
                column: "TipoFallaId_TipoFalla");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicios_TipoFallaId_TipoFalla1",
                table: "OrdenServicios",
                column: "TipoFallaId_TipoFalla1");

            migrationBuilder.CreateIndex(
                name: "IX_RefaccionesUsadas_OrdenServicioId_OrdenServicio",
                table: "RefaccionesUsadas",
                column: "OrdenServicioId_OrdenServicio");

            migrationBuilder.CreateIndex(
                name: "IX_RefaccionesUsadas_RefaccionId_Refaccion",
                table: "RefaccionesUsadas",
                column: "RefaccionId_Refaccion");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId_Rol",
                table: "Usuarios",
                column: "RolId_Rol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comprobantes");

            migrationBuilder.DropTable(
                name: "EventosOrdenes");

            migrationBuilder.DropTable(
                name: "RefaccionesUsadas");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "OrdenServicios");

            migrationBuilder.DropTable(
                name: "Refacciones");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "EstadoOrdenes");

            migrationBuilder.DropTable(
                name: "TipoFallas");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
