# ColegioSanJose.Web
📚 Proyecto Colegio San José

Sistema web para la gestión de expedientes académicos del Colegio San José.
Permite administrar alumnos, materias y expedientes, así como visualizar el promedio de notas por estudiante.

✅ Descripción General

El sistema permite:

Registrar información básica de los alumnos.

Administrar las materias que ofrece la institución.

Gestionar los expedientes, que relacionan alumnos y materias (relación muchos-a-muchos).

Registrar nota final y observaciones de cada expediente.

Visualizar una vista resumen con el promedio de calificaciones por alumno.

Implementado usando ASP.NET Core MVC y Entity Framework Core con operaciones CRUD completas.

✅ Tecnologías Utilizadas

.NET 8

ASP.NET Core MVC

C#

Entity Framework Core

SQL Server LocalDB (via (localdb)\MSSQLLocalDB)

Razor Views

✅ Requisitos Previos

Para ejecutar el proyecto se requiere:

✅ Visual Studio 2022 Community (última versión)

✅ .NET SDK 8

✅ SQL Server LocalDB (ya incluido con Visual Studio)

✅ Windows 10/11

No se requieren instalaciones adicionales.

✅ Instalación

Clona el repositorio:

git clone https://github.com/EdwinJGuevara/Proyecto-Colegio-San-Jose.git
cd Proyecto-Colegio-San-Jose

✅ Configuración de Base de Datos

La conexión se gestiona mediante appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ColegioSanJoseDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}


Si tienes migraciones configuradas, EF Core creará la base de datos automáticamente al ejecutar el proyecto desde Visual Studio.

✅ Ejecución

El proyecto se ejecuta directamente desde Visual Studio:

Abrir solución .sln

Seleccionar perfil IIS Express o el perfil del proyecto

Presionar Run (F5)

No requiere comandos adicionales.

✅ Estructura del Proyecto
/Controllers
    AlumnosController.cs
    MateriasController.cs
    ExpedientesController.cs
/Data
    ApplicationDbContext.cs
/Migrations
/Models
    Alumno.cs
    Materia.cs
    Expediente.cs
/Views
    /Alumnos
    /Materias
    /Expedientes
    /Home
    /Shared

✅ Funcionalidades
🧑‍🎓 Gestión de Alumnos

Agregar, editar, eliminar y consultar alumnos.

📘 Gestión de Materias

ABM/CRUD completo.

📄 Gestión de Expedientes

Relación muchos-a-muchos entre Alumnos y Materias.

Registro de notas y observaciones.

Listado mostrando:

Nombre del alumno

Materia

Nota final

Observaciones

📊 Promedio por Alumno

Vista dedicada que calcula y muestra el promedio de notas por estudiante.

✅ Variables de Entorno

No se utilizan variables externas.
Toda la configuración está dentro de appsettings.json bajo la clave:

DefaultConnection → conexión a SQL Server LocalDB

✅ Autor

Edwin José Avila Guevara

✅ Licencia

Este proyecto puede utilizar la licencia que prefieras.
Si no tienes una seleccionada, se recomienda MIT.
