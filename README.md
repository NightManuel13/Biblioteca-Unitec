# Sistema de Administración de Servicios de Biblioteca UNITEC

Aplicación web para la biblioteca de la Universidad de Tecnología y Comercio (UNITEC).
Gestiona cuatro servicios: préstamo de libros, impresiones y fotocopias, venta de papelería y préstamo de equipos de cómputo.

Proyecto de la asignatura, Release 1 (MVP).

## Stack

- C# con ASP.NET Core MVC (.NET 11)
- Entity Framework Core 11
- Microsoft SQL Server (LocalDB para desarrollo)
- Bootstrap 5 para la interfaz

## Requisitos

- .NET SDK 11
- SQL Server LocalDB (viene con Visual Studio) o SQL Server Express

## Cómo ejecutar

```bash
cd Biblioteca
dotnet tool restore
dotnet run
```

La app abre en `http://localhost:5203` (o `https://localhost:7129`, según el perfil).

La primera vez, la app crea la base `BibliotecaUnitec`, aplica las migraciones y carga los datos de prueba.

## Usuarios de prueba

Contraseña de todos: `unitec2026`

| Carné | Rol | Nota |
| --- | --- | --- |
| `ADM-001` | Administrador | Configuración y reportes |
| `BIB-001` | Bibliotecario | Mostrador: préstamos, ventas, equipos |
| `EST-001` | Estudiante | Carné válido, sin mora |
| `EST-002` | Estudiante | Tiene un préstamo vencido (prueba RN-01) |
| `DOC-001` | Docente | Consulta de recursos |
| `AUD-001` | Auditor | Solo lectura |

## Estructura

```
Biblioteca/
├── Controllers/    # rutas: una por módulo
├── Models/         # entidades y view models
├── Data/           # DbContext, datos de prueba y migraciones
├── Services/       # reglas de negocio (RN-01 a RN-12)
├── Views/          # páginas por módulo (Home, Account, Libros, ...)
└── wwwroot/        # css, js, img y librerías
```

El controller valida, llama al servicio y devuelve la vista. Las reglas de negocio viven en `Services/`.

## Reglas de negocio del Release 1

| ID | Regla |
| --- | --- |
| RN-01 | Solo se presta si el carné está activo y sin préstamos vencidos |
| RN-02 | Se descuenta 1 ejemplar al prestar y se suma 1 al devolver |
| RN-03 | Todo préstamo tiene fecha límite de devolución |
| RN-04 | Devolución tardía se marca "Entregado con retraso" |
| RN-05 | Un equipo solo se asigna si está disponible |
| RN-06 | Al devolver, el equipo pasa a disponible o a mantenimiento |
| RN-07 | Costo de impresión = páginas × copias × tarifa |
| RN-08 | Se imprime solo con el pago confirmado |
| RN-09 | Estado de impresión: Pendiente, En proceso, Completada, Cancelada |
| RN-10 | La venta no supera las existencias y descuenta inventario |
| RN-11 | Toda operación registra usuario, fecha y hora |
| RN-12 | El rol Auditor solo consulta |

## Etapas

- [x] Etapa 0: base del proyecto, login por roles, base de datos y datos de prueba
- [ ] Etapa 1: catálogo de libros
- [ ] Etapa 2: préstamo y devolución de libros
- [ ] Etapa 4: equipos de cómputo
- [ ] Etapa 5: impresiones
- [ ] Etapa 6: papelería
- [ ] Etapa 3: préstamos vencidos
- [ ] Etapa 7: auditoría y reportes
- [ ] Etapa 8: pruebas y manual de usuario

## Equipo

- Br. Manuel Alejandro García Castillo
- Br. Miguel Ángel Rodríguez Galeano
- Br. Olga Isaura Dávila Díaz

Docente: Prof. Luis Antonio Torres G.
