# ?? INSTRUCCIONES PARA DEMOSTRAR LA API AL PROFESOR

## ?? Pasos para la Demostración

### 1?? **Ejecutar la Aplicación**

Abre una terminal en Visual Studio (Ver ? Terminal) y ejecuta:

```bash
cd Lab12Torrico
dotnet run
```

**Verás algo como:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7158
      Now listening on: http://localhost:5075
```

---

### 2?? **Abrir la Interfaz Web Visual (RECOMENDADO)**

Abre tu navegador y ve a:

**https://localhost:7158** o **http://localhost:5075**

Verás una **página interactiva hermosa** con:
- ? **Enlaces directos** a todos los endpoints
- ? **Botones** para probar la API fácilmente
- ? **Tablas** con datos visuales
- ? **Formularios** para crear registros
- ? **Estadísticas** en tiempo real
- ? **Link directo a Swagger** en la cabecera

---

## ?? Demostración en 5 Minutos

### **Paso 1: Mostrar la Página Principal** ?
1. Abre **https://localhost:7158**
2. El profesor verá una interfaz profesional con diseño gradiente
3. En la cabecera hay un botón **"?? Abrir Swagger UI"**

### **Paso 2: Crear Datos de Ejemplo** ??
1. Haz clic en **"?? Crear Datos de Ejemplo"**
2. Confirma la acción
3. Verás que se crean:
   - ? 5 Estudiantes
   - ? 5 Cursos
   - ? 8 Matrículas
4. Las estadísticas se actualizan automáticamente

### **Paso 3: Usar Enlaces Directos** ??
En la sección **"?? Enlaces Directos para Probar la API"** hay links que abren directamente:
- `/api/Home` - Información general
- `/api/Estudiantes` - Ver JSON de estudiantes
- `/api/Cursos` - Ver JSON de cursos
- `/api/Matriculas` - Ver JSON con relaciones
- Swagger UI completo

**¡Haz clic en cualquiera y se abrirá en nueva pestaña con JSON!**

### **Paso 4: Ver Datos en Tablas** ??
1. En la sección **"????? Estudiantes"**, haz clic en **"?? Ver en Tabla"**
2. Verás una tabla bonita con todos los estudiantes
3. Cada fila tiene un botón **"??? Eliminar"**
4. Repite para **Cursos** y **Matrículas**

### **Paso 5: Demostrar Eliminación Lógica** ???
1. En la tabla de estudiantes, haz clic en **"??? Eliminar"** de un estudiante
2. El estudiante desaparece de la tabla
3. Haz clic en **"??? Ver Papelera"**
4. ¡Verás el JSON del estudiante eliminado! (campo `eliminado: true`)
5. Las estadísticas se actualizan mostrando "En Papelera"

### **Paso 6: Crear Nuevos Registros** ?
1. Haz clic en **"? Crear Nuevo"** en cualquier sección
2. Llena el formulario
3. Haz clic en **"Guardar"**
4. Actualiza la tabla para ver el nuevo registro

### **Paso 7: Mostrar Swagger UI** ??
1. Haz clic en el botón morado **"?? Abrir Swagger UI"** en la parte superior
2. O usa el link directo: **https://localhost:7158/swagger/index.html**
3. Verás TODOS los endpoints documentados:
   - GET, POST, PUT, DELETE
   - Endpoints de papelera
   - Endpoints de restauración
4. Haz clic en **"Try it out"** en cualquier endpoint
5. Ejecuta la operación directamente desde Swagger

---

## ?? Enlaces Rápidos para el Profesor

| Tipo | URL | Descripción |
|------|-----|-------------|
| **Demo Visual** | https://localhost:7158 | Página principal interactiva |
| **Swagger** | https://localhost:7158/swagger | Documentación completa de la API |
| **API Info** | https://localhost:7158/api/Home | JSON con información general |
| **Estadísticas** | https://localhost:7158/api/Home/Estadisticas | JSON con números |
| **Estudiantes** | https://localhost:7158/api/Estudiantes | JSON de estudiantes activos |
| **Cursos** | https://localhost:7158/api/Cursos | JSON de cursos activos |
| **Matrículas** | https://localhost:7158/api/Matriculas | JSON con datos relacionados |

---

## ??? Verificar en SQL Server Management Studio

### Conectarse:
- **Servidor:** LAB1502-018\SQLEXPRESS
- **Autenticación:** SQL Server Authentication
- **Usuario:** Tecsup
- **Contraseña:** Tecsup
- **Base de Datos:** Lab12TorricoDB

### Ver las tablas:
```sql
-- Ver estudiantes activos
SELECT * FROM ESTUDIANTES WHERE Eliminado = 0

-- Ver estudiantes eliminados (papelera)
SELECT * FROM ESTUDIANTES WHERE Eliminado = 1

-- Ver matrículas con información completa
SELECT 
    m.Id,
    e.Nombre AS Estudiante,
    e.Codigo AS CodEstudiante,
    c.Nombre AS Curso,
    c.Codigo AS CodCurso,
    m.FechaMatricula,
    m.Eliminado
FROM MATRICULA m
INNER JOIN ESTUDIANTES e ON m.EstudianteId = e.Id
INNER JOIN CURSO c ON m.CursoId = c.Id

-- Ver Foreign Keys
SELECT 
    fk.name AS FK_Name,
    OBJECT_NAME(fk.parent_object_id) AS Tabla,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS Columna
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fc ON fk.object_id = fc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('ESTUDIANTES', 'CURSO', 'MATRICULA')
```

---

## ?? Características Destacadas para Mostrar

### ? **1. Página Web Interactiva**
- Diseño profesional con gradiente
- Enlaces directos a todos los endpoints
- Botones grandes y fáciles de usar
- Tablas con datos en tiempo real

### ? **2. Enlaces Directos**
- Cada endpoint tiene un link que abre el JSON directamente
- Ideal para mostrar rápidamente los resultados
- No necesitas escribir URLs manualmente

### ? **3. Swagger UI Integrado**
- Documentación automática
- Probar POST, PUT, DELETE desde el navegador
- Ejemplos de JSON para cada endpoint
- ¡Muy profesional!

### ? **4. Eliminación Lógica**
- Los registros no se borran físicamente
- Se marcan como `eliminado: true`
- Puedes verlos en la papelera
- Se pueden restaurar con POST `/Restaurar/{id}`

### ? **5. Foreign Keys**
- Las matrículas muestran nombres, no solo IDs
- Relaciones correctamente configuradas
- No puedes eliminar en cascada (protegido)

### ? **6. Validaciones**
- Códigos únicos (no puedes duplicar)
- Campos requeridos
- No puedes matricular dos veces al mismo estudiante en el mismo curso

---

## ?? Endpoints Principales (con ejemplos)

### Home
```
GET  /api/Home                      ? Info de la API
GET  /api/Home/Estadisticas         ? Números de registros
POST /api/Home/InicializarDatos     ? Crear datos de ejemplo
```

### Estudiantes
```
GET    /api/Estudiantes                  ? Ver todos (activos)
GET    /api/Estudiantes/{id}             ? Ver uno por ID
GET    /api/Estudiantes/Papelera         ? Ver eliminados
POST   /api/Estudiantes                  ? Crear nuevo
PUT    /api/Estudiantes/{id}             ? Actualizar
DELETE /api/Estudiantes/{id}             ? Eliminar (lógico)
POST   /api/Estudiantes/Restaurar/{id}   ? Restaurar de papelera
DELETE /api/Estudiantes/Permanente/{id}  ? Eliminar físicamente
```

### Cursos (mismos endpoints que Estudiantes)
### Matrículas (mismos endpoints + filtros)
```
GET /api/Matriculas/Estudiante/{id}  ? Matrículas de un estudiante
GET /api/Matriculas/Curso/{id}       ? Matrículas de un curso
```

---

## ?? Tips para la Presentación

### **Orden Recomendado:**

1. **Abrir la página principal** (https://localhost:7158)
   - Mostrar el diseño profesional
   - Señalar el botón de Swagger

2. **Crear datos de ejemplo**
   - Un solo clic y se crea todo
   - Mostrar las estadísticas

3. **Usar enlaces directos**
   - Clic en "Ver Todos los Estudiantes"
   - Se abre JSON en nueva pestaña
   - Profesional y rápido

4. **Mostrar tablas**
   - Clic en "Ver en Tabla"
   - Datos visuales
   - Botón de eliminar

5. **Demostrar eliminación lógica**
   - Eliminar un registro
   - Ver papelera
   - ¡Está ahí!

6. **Abrir Swagger**
   - Documentación completa
   - Probar un POST desde allí
   - Muy profesional

7. **Mostrar SQL Server**
   - Base de datos real creada
   - Tablas con datos
   - Foreign Keys funcionando

---

## ?? Si algo falla

### Error de conexión a BD:
```bash
cd Lab12Torrico
dotnet ef database update
```

### Puerto ocupado:
- Cierra otras instancias
- Usa Ctrl+C para detener

### No se ven enlaces de Swagger:
- Verifica que usas **https://localhost:7158**
- No http://localhost:5075 (aunque ambos funcionan)

### Certificado SSL:
- Si el navegador advierte sobre certificado
- Clic en "Avanzado" ? "Continuar"

---

## ?? Capturas Sugeridas para Presentación

1. ? Página principal con estadísticas
2. ? Enlaces directos (muestra lo organizado)
3. ? Tabla con estudiantes
4. ? Formulario de creación
5. ? JSON de respuesta en la parte inferior
6. ? Swagger UI abierto
7. ? SQL Server con las tablas
8. ? Papelera con registros eliminados

---

## ?? Puntos Clave para Mencionar al Profesor

? **API REST completa** con .NET 8
? **Entity Framework Core 9** con migraciones
? **SQL Server** con autenticación
? **Eliminación lógica** (Soft Delete) implementada
? **Foreign Keys** con restricciones
? **Interfaz web** de demostración incluida
? **Enlaces directos** para probar rápidamente
? **Swagger UI** para documentación profesional
? **Tablas visuales** con datos en tiempo real
? **CRUD completo** para 3 entidades relacionadas
? **Validaciones** y restricciones de integridad
? **Basurero de reciclaje** funcional

---

## ?? Frase para el Profesor

> "Profesor, he creado una API REST completa con .NET 8 y Entity Framework. 
> Tiene eliminación lógica, foreign keys, y está lista para demostrar. 
> Puede probarla de 3 formas: la interfaz web interactiva, Swagger UI, 
> o directamente en SQL Server Management Studio. 
> Todo está documentado y funcionando."

---

**¡Éxito en tu presentación! ????**

La API está **100% funcional**, **profesional** y **lista para impresionar**.
