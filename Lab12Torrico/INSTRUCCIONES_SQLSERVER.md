# Instrucciones para Conectar con SQL Server Management Studio

## Datos de Conexión

**Servidor:** LAB1502-018\SQLEXPRESS

**Tipo de Autenticación:** Autenticación de SQL Server

**Usuario:** Tecsup

**Contraseña:** Tecsup

**Base de Datos:** Lab12TorricoDB

## Pasos para Conectarse

1. Abrir SQL Server Management Studio (SSMS)

2. En la ventana "Connect to Server":
   - Server type: Database Engine
   - Server name: LAB1502-018\SQLEXPRESS
   - Authentication: SQL Server Authentication
   - Login: Tecsup
   - Password: Tecsup

3. Hacer clic en "Connect"

4. En el Object Explorer, expandir:
   - Databases ? Lab12TorricoDB ? Tables

## Tablas Creadas

Encontrará las siguientes tablas:

1. **dbo.ESTUDIANTES**
   - Id (int, PK)
   - Nombre (nvarchar(100))
   - Codigo (nvarchar(50)) - UNIQUE
   - Email (nvarchar(100))
   - Eliminado (bit)

2. **dbo.CURSO**
   - Id (int, PK)
   - Nombre (nvarchar(100))
   - Codigo (nvarchar(10)) - UNIQUE
   - Creditos (int)
   - Eliminado (bit)

3. **dbo.MATRICULA**
   - Id (int, PK)
   - EstudianteId (int, FK)
   - CursoId (int, FK)
   - FechaMatricula (datetime2)
   - Eliminado (bit)

4. **dbo.__EFMigrationsHistory** (tabla de sistema de EF Core)

## Consultas Útiles

### Ver todos los estudiantes activos
```sql
SELECT * FROM ESTUDIANTES WHERE Eliminado = 0
```

### Ver estudiantes en papelera
```sql
SELECT * FROM ESTUDIANTES WHERE Eliminado = 1
```

### Ver todos los cursos activos
```sql
SELECT * FROM CURSO WHERE Eliminado = 0
```

### Ver matrículas con información relacionada
```sql
SELECT 
    m.Id,
    e.Nombre AS Estudiante,
    e.Codigo AS CodigoEstudiante,
    c.Nombre AS Curso,
    c.Codigo AS CodigoCurso,
    m.FechaMatricula,
    m.Eliminado
FROM MATRICULA m
INNER JOIN ESTUDIANTES e ON m.EstudianteId = e.Id
INNER JOIN CURSO c ON m.CursoId = c.Id
WHERE m.Eliminado = 0
```

### Ver estadísticas
```sql
SELECT 
    (SELECT COUNT(*) FROM ESTUDIANTES WHERE Eliminado = 0) AS EstudiantesActivos,
    (SELECT COUNT(*) FROM ESTUDIANTES WHERE Eliminado = 1) AS EstudiantesEliminados,
    (SELECT COUNT(*) FROM CURSO WHERE Eliminado = 0) AS CursosActivos,
    (SELECT COUNT(*) FROM CURSO WHERE Eliminado = 1) AS CursosEliminados,
    (SELECT COUNT(*) FROM MATRICULA WHERE Eliminado = 0) AS MatriculasActivas,
    (SELECT COUNT(*) FROM MATRICULA WHERE Eliminado = 1) AS MatriculasEliminadas
```

### Ver Foreign Keys
```sql
SELECT 
    fk.name AS ForeignKey_Name,
    tp.name AS Parent_Table,
    cp.name AS Parent_Column,
    tr.name AS Referenced_Table,
    cr.name AS Referenced_Column
FROM sys.foreign_keys AS fk
INNER JOIN sys.tables AS tp ON fk.parent_object_id = tp.object_id
INNER JOIN sys.tables AS tr ON fk.referenced_object_id = tr.object_id
INNER JOIN sys.foreign_key_columns AS fkc ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.columns AS cp ON fkc.parent_column_id = cp.column_id AND fkc.parent_object_id = cp.object_id
INNER JOIN sys.columns AS cr ON fkc.referenced_column_id = cr.column_id AND fkc.referenced_object_id = cr.object_id
WHERE tp.name IN ('ESTUDIANTES', 'CURSO', 'MATRICULA')
ORDER BY tp.name, fk.name
```

## Verificar la Estructura

### Ver índices
```sql
SELECT 
    t.name AS TableName,
    i.name AS IndexName,
    i.is_unique AS IsUnique,
    c.name AS ColumnName
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('ESTUDIANTES', 'CURSO', 'MATRICULA')
ORDER BY t.name, i.name
```

## Notas Importantes

- Las tablas tienen eliminación lógica (campo Eliminado)
- Los códigos de estudiantes y cursos son únicos
- Las matrículas tienen restricciones de Foreign Key
- No se permite eliminar en cascada (DeleteBehavior.Restrict)
