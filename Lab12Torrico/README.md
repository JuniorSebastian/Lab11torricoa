# Lab12Torrico - API de Gestión Académica

## Descripción
API REST desarrollada en ASP.NET Core 8 con Entity Framework Core para la gestión de estudiantes, cursos y matrículas. 
Incluye eliminación lógica (basurero de reciclaje) y conexión a SQL Server.

## Configuración de Base de Datos
- **Servidor**: LAB1502-018\SQLEXPRESS
- **Base de Datos**: Lab12TorricoDB
- **Usuario**: Tecsup
- **Contraseña**: Tecsup

## Estructura de Tablas

### ESTUDIANTES
- Id (int, PK, Identity)
- Nombre (nvarchar(100), NOT NULL)
- Codigo (nvarchar(50), NOT NULL, UNIQUE)
- Email (nvarchar(100))
- Eliminado (bit, NOT NULL) - Para eliminación lógica

### CURSO
- Id (int, PK, Identity)
- Nombre (nvarchar(100), NOT NULL)
- Codigo (nvarchar(10), NOT NULL, UNIQUE)
- Creditos (int, NOT NULL)
- Eliminado (bit, NOT NULL) - Para eliminación lógica

### MATRICULA
- Id (int, PK, Identity)
- EstudianteId (int, FK -> ESTUDIANTES, NOT NULL)
- CursoId (int, FK -> CURSO, NOT NULL)
- FechaMatricula (datetime2, NOT NULL)
- Eliminado (bit, NOT NULL) - Para eliminación lógica

## Endpoints de la API

### Home
- **GET** `/api/Home` - Información general y lista de endpoints
- **GET** `/api/Home/Estadisticas` - Estadísticas de la base de datos
- **POST** `/api/Home/InicializarDatos` - Crear datos de ejemplo

### Estudiantes
- **GET** `/api/Estudiantes` - Obtener todos los estudiantes activos
- **GET** `/api/Estudiantes/{id}` - Obtener estudiante por ID
- **GET** `/api/Estudiantes/Papelera` - Obtener estudiantes eliminados (papelera)
- **POST** `/api/Estudiantes` - Crear nuevo estudiante
- **PUT** `/api/Estudiantes/{id}` - Actualizar estudiante
- **DELETE** `/api/Estudiantes/{id}` - Eliminar estudiante (eliminación lógica)
- **POST** `/api/Estudiantes/Restaurar/{id}` - Restaurar estudiante desde papelera
- **DELETE** `/api/Estudiantes/Permanente/{id}` - Eliminar permanentemente

### Cursos
- **GET** `/api/Cursos` - Obtener todos los cursos activos
- **GET** `/api/Cursos/{id}` - Obtener curso por ID
- **GET** `/api/Cursos/Papelera` - Obtener cursos eliminados (papelera)
- **POST** `/api/Cursos` - Crear nuevo curso
- **PUT** `/api/Cursos/{id}` - Actualizar curso
- **DELETE** `/api/Cursos/{id}` - Eliminar curso (eliminación lógica)
- **POST** `/api/Cursos/Restaurar/{id}` - Restaurar curso desde papelera
- **DELETE** `/api/Cursos/Permanente/{id}` - Eliminar permanentemente

### Matrículas
- **GET** `/api/Matriculas` - Obtener todas las matrículas activas (con datos relacionados)
- **GET** `/api/Matriculas/{id}` - Obtener matrícula por ID
- **GET** `/api/Matriculas/Papelera` - Obtener matrículas eliminadas (papelera)
- **GET** `/api/Matriculas/Estudiante/{estudianteId}` - Obtener matrículas de un estudiante
- **GET** `/api/Matriculas/Curso/{cursoId}` - Obtener matrículas de un curso
- **POST** `/api/Matriculas` - Crear nueva matrícula
- **PUT** `/api/Matriculas/{id}` - Actualizar matrícula
- **DELETE** `/api/Matriculas/{id}` - Eliminar matrícula (eliminación lógica)
- **POST** `/api/Matriculas/Restaurar/{id}` - Restaurar matrícula desde papelera
- **DELETE** `/api/Matriculas/Permanente/{id}` - Eliminar permanentemente

## Ejemplos de Uso

### Crear Estudiante
```json
POST /api/Estudiantes
Content-Type: application/json

{
  "nombre": "Juan Pérez",
  "codigo": "EST001",
  "email": "juan.perez@tecsup.edu.pe"
}
```

### Crear Curso
```json
POST /api/Cursos
Content-Type: application/json

{
  "nombre": "Programación I",
  "codigo": "PRO101",
  "creditos": 4
}
```

### Crear Matrícula
```json
POST /api/Matriculas
Content-Type: application/json

{
  "estudianteId": 1,
  "cursoId": 1,
  "fechaMatricula": "2025-01-07T00:00:00"
}
```

## Flujo de Eliminación Lógica

1. **Eliminar** (Mover a papelera): `DELETE /api/[Entidad]/{id}`
   - El registro se marca como eliminado (Eliminado = true)
   - No aparece en consultas normales

2. **Ver Papelera**: `GET /api/[Entidad]/Papelera`
   - Lista todos los registros eliminados

3. **Restaurar**: `POST /api/[Entidad]/Restaurar/{id}`
   - Restaura el registro (Eliminado = false)
   - Vuelve a aparecer en consultas normales

4. **Eliminar Permanentemente**: `DELETE /api/[Entidad]/Permanente/{id}`
   - Elimina el registro físicamente de la base de datos
   - **¡No se puede recuperar!**

## Inicializar Base de Datos

Para crear datos de ejemplo:
```
POST /api/Home/InicializarDatos
```

Esto creará:
- 5 estudiantes
- 5 cursos
- 8 matrículas

## Comandos para Migraciones

```bash
# Crear migración
dotnet ef migrations add NombreMigracion --project Lab12Torrico/Lab12Torrico.csproj

# Aplicar migración
dotnet ef database update --project Lab12Torrico/Lab12Torrico.csproj

# Eliminar última migración
dotnet ef migrations remove --project Lab12Torrico/Lab12Torrico.csproj
```

## Ejecutar la Aplicación

```bash
cd Lab12Torrico
dotnet run
```

La API estará disponible en:
- HTTPS: https://localhost:7xxx
- HTTP: http://localhost:5xxx
- Swagger UI: https://localhost:7xxx/swagger

## Tecnologías Utilizadas
- ASP.NET Core 8
- Entity Framework Core 9
- SQL Server
- Swagger/OpenAPI

## Características Especiales
? Eliminación lógica (Soft Delete)
? Basurero de reciclaje
? Foreign Keys con restricciones
? Validaciones de datos
? Índices únicos
? Filtros globales
? Documentación Swagger automática
? Relaciones Many-to-Many a través de Matrícula

## Notas
- Los filtros globales ocultan automáticamente los registros eliminados en las consultas normales
- Use `IgnoreQueryFilters()` para ver registros eliminados
- Las Foreign Keys tienen `DeleteBehavior.Restrict` para prevenir eliminación en cascada
- La base de datos se crea automáticamente al ejecutar las migraciones
