using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Data;

public static class DbSeeder
{
    public const string ContrasenaInicial = "unitec2026";

    public static async Task SeedAsync(BibliotecaContext db)
    {
        if (db.Usuarios.Any() || db.Libros.Any()) return;

        var usuarios = new List<(string Carne, string Nombre, string Correo, Rol Rol)>
        {
            ("ADM-001", "Administrador del sistema", "admin@unitec.edu.ni", Rol.Administrador),
            ("BIB-001", "Ana Bibliotecaria", "biblioteca@unitec.edu.ni", Rol.Bibliotecario),
            ("EST-001", "Manuel García", "est001@unitec.edu.ni", Rol.Estudiante),
            ("EST-002", "Olga Dávila", "est002@unitec.edu.ni", Rol.Estudiante),
            ("DOC-001", "Luis Torres", "doc001@unitec.edu.ni", Rol.Docente),
            ("AUD-001", "Auditor externo", "auditor@unitec.edu.ni", Rol.Auditor)
        };

        foreach (var u in usuarios)
        {
            var (hash, salt) = Services.PasswordHasher.Crear(ContrasenaInicial);
            db.Usuarios.Add(new Usuario
            {
                Carne = u.Carne,
                Nombre = u.Nombre,
                Correo = u.Correo,
                Rol = u.Rol,
                Activo = true,
                ContrasenaHash = hash,
                ContrasenaSalt = salt
            });
        }

        db.Libros.AddRange(
            new Libro { Titulo = "Análisis y diseño de sistemas", Autor = "Kendall y Kendall", Categoria = "Sistemas", Anio = "2011", CantidadTotal = 4, CantidadDisponible = 4 },
            new Libro { Titulo = "Ingeniería de software", Autor = "Sommerville", Categoria = "Sistemas", Anio = "2016", CantidadTotal = 3, CantidadDisponible = 3 },
            new Libro { Titulo = "Clean Architecture", Autor = "Robert C. Martin", Categoria = "Programación", Anio = "2017", CantidadTotal = 2, CantidadDisponible = 2 },
            new Libro { Titulo = "User Story Mapping", Autor = "Jeff Patton", Categoria = "Metodologías", Anio = "2014", CantidadTotal = 1, CantidadDisponible = 1 },
            new Libro { Titulo = "Cálculo de una variable", Autor = "Stewart", Categoria = "Matemática", Anio = "2018", CantidadTotal = 5, CantidadDisponible = 5 }
        );

        db.Productos.AddRange(
            new Producto { Nombre = "Cuaderno universitario 100 hojas", Categoria = "Papelería", Precio = 45m, Existencias = 30 },
            new Producto { Nombre = "Lapicero azul", Categoria = "Papelería", Precio = 12m, Existencias = 80 },
            new Producto { Nombre = "Resma de papel carta", Categoria = "Papelería", Precio = 180m, Existencias = 10 },
            new Producto { Nombre = "Folder manila", Categoria = "Papelería", Precio = 8m, Existencias = 60 }
        );

        db.Equipos.AddRange(
            new Equipo { Codigo = "PC-01", Descripcion = "Computadora de escritorio Dell", Estado = EstadoEquipo.Disponible },
            new Equipo { Codigo = "PC-02", Descripcion = "Computadora de escritorio HP", Estado = EstadoEquipo.Disponible },
            new Equipo { Codigo = "PC-03", Descripcion = "Laptop Lenovo", Estado = EstadoEquipo.Disponible },
            new Equipo { Codigo = "PC-04", Descripcion = "Computadora de escritorio Lenovo", Estado = EstadoEquipo.EnMantenimiento }
        );

        db.TarifasImpresion.Add(new TarifaImpresion
        {
            Nombre = "Tarifa general",
            PrecioPaginaBlancoNegro = 2m,
            PrecioPaginaColor = 5m,
            PrecioPaginaBlancoNegroDobleCara = 1.5m,
            PrecioPaginaColorDobleCara = 4m,
            Activa = true
        });

        await db.SaveChangesAsync();

        // Préstamo vencido de ejemplo para probar RN-01 (carné con mora).
        var libro = db.Libros.First();
        var usuarioMora = db.Usuarios.First(u => u.Carne == "EST-002");
        db.PrestamosLibros.Add(new PrestamoLibro
        {
            LibroId = libro.Id,
            UsuarioId = usuarioMora.Id,
            FechaPrestamo = DateTime.Now.AddDays(-10),
            FechaLimite = DateTime.Now.AddDays(-5),
            Estado = EstadoPrestamo.Activo
        });
        libro.CantidadDisponible--;
        await db.SaveChangesAsync();
    }
}
