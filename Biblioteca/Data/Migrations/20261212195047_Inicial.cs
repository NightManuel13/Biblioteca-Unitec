using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biblioteca.Data.Migrations;

/// <inheritdoc />
public partial class _20261212195047_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Bitacora",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: true),
                Usuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Accion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Detalle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Ip = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bitacora", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Equipos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Estado = table.Column<int>(type: "int", nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Libros",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Titulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Autor = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Categoria = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Anio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                CantidadTotal = table.Column<int>(type: "int", nullable: false),
                CantidadDisponible = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Libros", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Productos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Categoria = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Existencias = table.Column<int>(type: "int", nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Productos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TarifasImpresion",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                PrecioPaginaBlancoNegro = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                PrecioPaginaColor = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                PrecioPaginaBlancoNegroDobleCara = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                PrecioPaginaColorDobleCara = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Activa = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TarifasImpresion", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Carne = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Correo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                Rol = table.Column<int>(type: "int", nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false),
                ContrasenaHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ContrasenaSalt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AsignacionesEquipos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EquipoId = table.Column<int>(type: "int", nullable: false),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                Incidencia = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AsignacionesEquipos", x => x.Id);
                table.ForeignKey(
                    name: "FK_AsignacionesEquipos_Equipos_EquipoId",
                    column: x => x.EquipoId,
                    principalTable: "Equipos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AsignacionesEquipos_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PrestamosLibros",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LibroId = table.Column<int>(type: "int", nullable: false),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                FechaPrestamo = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaLimite = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaDevolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                Estado = table.Column<int>(type: "int", nullable: false),
                Observacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrestamosLibros", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrestamosLibros_Libros_LibroId",
                    column: x => x.LibroId,
                    principalTable: "Libros",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PrestamosLibros_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SolicitudesImpresion",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                Paginas = table.Column<int>(type: "int", nullable: false),
                Copias = table.Column<int>(type: "int", nullable: false),
                Color = table.Column<bool>(type: "bit", nullable: false),
                DobleCara = table.Column<bool>(type: "bit", nullable: false),
                Costo = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Pagado = table.Column<bool>(type: "bit", nullable: false),
                Estado = table.Column<int>(type: "int", nullable: false),
                Incidencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SolicitudesImpresion", x => x.Id);
                table.ForeignKey(
                    name: "FK_SolicitudesImpresion_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ventas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: true),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Total = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Comprobante = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ventas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ventas_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "DetalleVentas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VentaId = table.Column<int>(type: "int", nullable: false),
                ProductoId = table.Column<int>(type: "int", nullable: false),
                Cantidad = table.Column<int>(type: "int", nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetalleVentas", x => x.Id);
                table.ForeignKey(
                    name: "FK_DetalleVentas_Productos_ProductoId",
                    column: x => x.ProductoId,
                    principalTable: "Productos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DetalleVentas_Ventas_VentaId",
                    column: x => x.VentaId,
                    principalTable: "Ventas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AsignacionesEquipos_EquipoId",
            table: "AsignacionesEquipos",
            column: "EquipoId");

        migrationBuilder.CreateIndex(
            name: "IX_AsignacionesEquipos_UsuarioId",
            table: "AsignacionesEquipos",
            column: "UsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleVentas_ProductoId",
            table: "DetalleVentas",
            column: "ProductoId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleVentas_VentaId",
            table: "DetalleVentas",
            column: "VentaId");

        migrationBuilder.CreateIndex(
            name: "IX_PrestamosLibros_LibroId",
            table: "PrestamosLibros",
            column: "LibroId");

        migrationBuilder.CreateIndex(
            name: "IX_PrestamosLibros_UsuarioId",
            table: "PrestamosLibros",
            column: "UsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_SolicitudesImpresion_UsuarioId",
            table: "SolicitudesImpresion",
            column: "UsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Usuarios_Carne",
            table: "Usuarios",
            column: "Carne",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ventas_UsuarioId",
            table: "Ventas",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AsignacionesEquipos");

        migrationBuilder.DropTable(
            name: "Bitacora");

        migrationBuilder.DropTable(
            name: "DetalleVentas");

        migrationBuilder.DropTable(
            name: "PrestamosLibros");

        migrationBuilder.DropTable(
            name: "SolicitudesImpresion");

        migrationBuilder.DropTable(
            name: "TarifasImpresion");

        migrationBuilder.DropTable(
            name: "Equipos");

        migrationBuilder.DropTable(
            name: "Productos");

        migrationBuilder.DropTable(
            name: "Ventas");

        migrationBuilder.DropTable(
            name: "Libros");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
