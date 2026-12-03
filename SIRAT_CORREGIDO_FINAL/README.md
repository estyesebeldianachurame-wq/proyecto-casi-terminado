# SIRAT – Sistema de Registro de Menores Desaparecidos

Proyecto en C# (Windows Forms) con SQL Server. Para abrirlo: doble clic en **SIRAT.sln** y F5.

## Antes de ejecutar

1. Abre **BaseDatos/BaseDatos_SIRAT_Completa.sql** en SQL Server Management Studio y ejecútalo ENTERO (F5).
   Crea la base `Desaparecidos`, las 10 tablas, los 4 estados del caso (En_investigacion, Resuelto, Cerrado, Archivado)
   y el usuario para entrar: **admin** / **1234**. Si ya tenías una base `Desaparecidos` vieja, al comienzo del archivo
   están las 4 líneas (comentadas) para borrarla primero.
2. En `SIRAT/ConexionBD.cs` está la cadena de conexión:
   `Data Source=DESKTOP-J9OOF9M;Initial Catalog=Desaparecidos;Integrated Security=True`.
   `Data Source` debe ser igual al "Nombre del servidor" que aparece al abrir SQL Server Management Studio
   (si allí dice `DESKTOP-J9OOF9M\SQLEXPRESS`, escríbelo completo).
3. Para el PDF del reporte hace falta iTextSharp 5.5.13.3 (ver el final de este archivo).
4. Entra con **admin / 1234**. Los demás usuarios se crean en FrmUsuario; el rol sale de la columna Rol de la tabla USUARIO.

## Permisos por rol

`FrmLogin` lee el Rol de USUARIO y lo guarda en `Sesion.Usuario` y `Sesion.Rol` (clase `Sesion.cs`).

| | ADMINISTRADOR | INVESTIGADOR |
|---|---|---|
| Menú: PERSONAL y USUARIO (ROL) | Se ven | Se ocultan (`Visible = false`) |
| FrmDenunciante, FrmMenorDesaparecido, FrmCaso | GUARDAR, MODIFICAR y ELIMINAR | Solo GUARDAR (MODIFICAR y ELIMINAR con `Enabled = false`) |
| FrmConsulta y FrmReportes (GENERAR e IMPRIMIR) | Sin bloqueo | Sin bloqueo |

El código de esos permisos está al inicio de `FrmMenu.cs`, `FrmDenunciante.cs`, `FrmMenorDesaparecido.cs` y `FrmCaso.cs`.

## Formularios (cada uno con su .cs, .Designer.cs y .resx)

| Archivo | Para qué sirve |
|---|---|
| FrmLogin | Ingresar con usuario y contraseña; guarda el rol en Sesion |
| FrmMenu | Menú lateral; oculta PERSONAL y USUARIO al Investigador y abre los demás formularios dentro del panel |
| FrmPersonal | Registrar y eliminar personal (solo Administrador) |
| FrmUsuario | Crear y eliminar usuarios del sistema (solo Administrador) |
| FrmDenunciante | Guardar, modificar y eliminar denunciantes |
| FrmMenorDesaparecido | Guardar, modificar y eliminar menores, con su foto y sus discapacidades |
| FrmCaso | Guardar, modificar y eliminar casos (une menor, denunciante y encargado) |
| FrmConsulta | Buscar menores (todos y con discapacidad); doble clic abre al menor |
| FrmReportes | Reporte estadístico (4 conteos) con PDF en el Escritorio; cambiar la condición de un caso resuelto |

Los archivos `.Designer.cs` y `.resx` son los del diseño original. Solo cambió el nombre de la clase en
FrmLogin (antes FrmINICIO), FrmConsulta (antes FrmBuscarMenoresDiscapacidad) y FrmReportes (antes FrmReporteEstadistico).

## Lo que usa el código (solo lo básico de clase)

`SqlConnection con = ConexionBD.Conectar();` → `SqlCommand` → `Parameters.AddWithValue` → `ExecuteNonQuery / ExecuteScalar`
→ `SqlDataAdapter` + `DataTable` + `dgv.DataSource`, con `if`, `foreach` y `try / catch` simples.
No hay var, lambda, LINQ, async, using( ), PrintDocument, Graphics, clases helper ni transacciones.

## Para la exposición: qué hace cada botón

- **FrmLogin** – INGRESAR: busca el usuario y la clave en USUARIO, guarda el rol en Sesion y abre el menú · LIMPIAR: borra los campos · SALIR: cierra el programa.
- **FrmMenu** – Cada botón abre su formulario en el panel · PERSONAL y USUARIO solo los ve el Administrador · CERRAR SESION vuelve al Login.
- **FrmPersonal** – GUARDAR: INSERT en PERSONAL · ELIMINAR: DELETE del personal elegido en la lista · LIMPIAR: vacía los campos · VOLVER AL MENÚ: cierra el formulario.
- **FrmUsuario** – GUARDAR: INSERT en USUARIO (si las contraseñas no coinciden avisa y no guarda) · ELIMINAR: DELETE · LIMPIAR · VOLVER AL MENÚ.
- **FrmDenunciante** – GUARDAR: INSERT · MODIFICAR: UPDATE del denunciante elegido · ELIMINAR: DELETE · LIMPIAR · VOLVER AL MENÚ.
- **FrmMenorDesaparecido** – CARGAR FOTO: elige la imagen · + AGREGAR: pone una discapacidad en la tabla · GUARDAR: INSERT del menor y sus discapacidades · MODIFICAR: UPDATE por CI · ELIMINAR: DELETE por CI · LIMPIAR · BUSCAR MENORES CON DISCAPACIDAD: abre FrmConsulta.
- **FrmCaso** – GUARDAR: INSERT del caso y lo une con menor, denunciante y encargado · MODIFICAR: UPDATE por número de caso · ELIMINAR: DELETE · LIMPIAR · VOLVER AL MENÚ.
- **FrmConsulta** – BUSCAR / escribir en el buscador: SELECT con LIKE · LIMPIAR: borra la búsqueda · doble clic en una fila: abre al menor en FrmMenorDesaparecido.
- **FrmReportes** – GENERAR: 4 conteos con COUNT(*) y GROUP BY (casos por estado, casos por unidad, menores por género, casos por mes) · IMPRIMIR / EXPORTAR PDF: guarda el reporte en un PDF en el Escritorio con iTextSharp (título, fecha, tabla y totales) · GUARDAR (condición): cambia el estado del caso a Resuelto (con vida) o Cerrado (sin vida).

## Tablas y columnas que usa el código

PERSONAL(ID_Personal, Nombres, ApellidoP, ApellidoM, CI, Cargo, Unidad, Telefono, Correo, Estado) ·
USUARIO(ID_Usuario, ID_Personal, Usuario, Contrasena, Rol, Estado) · ESTADO_CASO(ID_Estado, Nombre_Estado) ·
CASO(ID_Caso, Nro_Caso, Relato, Fecha_Caso, Lugar_D, ID_Estado, Departamento) ·
M_DESAPARECIDO(ID_Menor, Nombres, Apellido_P, Apellido_M, CI, Fecha_Nacimiento, Genero, Nacionalidad, Estatura, Senas_Particulares, Fotografia, Fecha_Desaparicion, ID_Caso) ·
DENUNCIANTE(ID_Denunciante, Nombre, Apellido_P, Apellido_M, CI, Telefono, Vinculo) ·
REPORTA(ID_Denunciante, ID_Caso, Hora, Lugar, Fecha_de_Reporte) · ENCARGADO(ID_Personal, ID_Caso) ·
DISCAPACIDAD(ID_Discapacidad, Nombre_Discapacidad, Tipo, Descripcion) · DETALLE_DISCAPACIDAD(ID_Detalle, ID_Menor, ID_Discapacidad).

Se asume que los ID son automáticos (IDENTITY). Los estados que busca el programa por nombre son **En_investigacion, Resuelto, Cerrado y Archivado**.
Todas estas tablas las crea **BaseDatos/BaseDatos_SIRAT_Completa.sql** (con IDENTITY en los ID, como asume el código).

## Campos del diseño que NO se guardan en la base

El diseño original tiene campos que no tienen columna en las tablas del diagrama ER, por eso se muestran pero no se guardan:
NIVEL DE ALERTA (FrmCaso), DIRECCIÓN (FrmDenunciante), fecha de localización (FrmReportes).
En FrmPersonal, UNIDAD no tiene casilla en el diseño, así que no se envía en el INSERT.
En FrmReportes los datos de la institución solo salen en el PDF del reporte.

## SELECT, INSERT, UPDATE y DELETE de cada formulario

### FrmLogin

```sql
SELECT COUNT(*)
    FROM USUARIO
    WHERE Usuario = @usuario
    AND Contrasena = @clave
    AND Estado = 'Activo'

SELECT Rol
    FROM USUARIO
    WHERE Usuario = @usuario
    AND Contrasena = @clave
```

### FrmPersonal

```sql
SELECT ID_Personal AS ID, Nombres, ApellidoP + ' ' + ApellidoM AS APELLIDOS, CI, Cargo, Unidad, Telefono, Estado
    FROM PERSONAL
    WHERE (Nombres LIKE @buscar OR ApellidoP LIKE @buscar OR CI LIKE @buscar)
    AND (@cargo = 'Todos' OR Cargo = @cargo)

INSERT INTO PERSONAL (Nombres, ApellidoP, ApellidoM, CI, Cargo, Telefono, Correo, Estado)
    VALUES (@nombres, @paterno, @materno, @ci, @cargo, @telefono, @correo, @estado)

DELETE
    FROM PERSONAL
    WHERE ID_Personal = @id
```

### FrmUsuario

```sql
SELECT ID_Personal, Nombres
    FROM PERSONAL
    WHERE Estado = 'Activo'

SELECT u.ID_Usuario AS ID, u.Usuario, p.Nombres AS Personal, p.Cargo, u.Rol, u.Estado
    FROM USUARIO u, PERSONAL p
    WHERE u.ID_Personal = p.ID_Personal
    AND (u.Usuario LIKE @buscar OR p.Nombres LIKE @buscar)
    AND (@rol = 'Todos' OR u.Rol = @rol)

SELECT COUNT(*)
    FROM USUARIO
    WHERE Usuario = @usuario

INSERT INTO USUARIO (ID_Personal, Usuario, Contrasena, Rol, Estado)
    VALUES (@personal, @usuario, @clave, @rol, @estado)

DELETE
    FROM USUARIO
    WHERE ID_Usuario = @id
```

### FrmDenunciante

```sql
SELECT ID_Denunciante AS ID, Nombre AS Nombres, Apellido_P + ' ' + ISNULL(Apellido_M, '') AS Apellidos, CI, Telefono, Vinculo AS Parentesco
    FROM DENUNCIANTE
    WHERE Nombre LIKE @buscar OR Apellido_P LIKE @buscar OR CI LIKE @buscar

INSERT INTO DENUNCIANTE (Nombre, Apellido_P, Apellido_M, CI, Telefono, Vinculo)
    VALUES (@nombre, @paterno, @materno, @ci, @telefono, @vinculo)

UPDATE DENUNCIANTE SET Nombre = @nombre, Apellido_P = @paterno, Apellido_M = @materno, CI = @ci, Telefono = @telefono, Vinculo = @vinculo
    WHERE ID_Denunciante = @id

DELETE
    FROM REPORTA
    WHERE ID_Denunciante = @id

DELETE
    FROM DENUNCIANTE
    WHERE ID_Denunciante = @id

SELECT ID_Denunciante, Nombre, Apellido_P, Apellido_M, CI, Telefono, Vinculo
    FROM DENUNCIANTE
    WHERE ID_Denunciante = @id
```

### FrmMenorDesaparecido

```sql
SELECT ID_Discapacidad, Nombre_Discapacidad, Tipo, Descripcion
    FROM DISCAPACIDAD

SELECT ID_Caso
    FROM CASO
    WHERE Nro_Caso = @nro

INSERT INTO DISCAPACIDAD (Nombre_Discapacidad, Tipo, Descripcion)
    VALUES (@nombre, @tipo, @descripcion);
    SELECT SCOPE_IDENTITY()

INSERT INTO DETALLE_DISCAPACIDAD (ID_Menor, ID_Discapacidad)
    VALUES (@menor, @disc)

SELECT ID_Menor
    FROM M_DESAPARECIDO
    WHERE CI = @ci

SELECT m.ID_Menor, m.Nombres, m.Apellido_P, m.Apellido_M, m.CI, m.Fecha_Nacimiento, m.Genero, m.Nacionalidad, m.Estatura, m.Senas_Particulares, m.Fotografia, m.Fecha_Desaparicion, c.Nro_Caso
    FROM M_DESAPARECIDO m
    LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso
    WHERE m.ID_Menor = @id

SELECT d.ID_Discapacidad, d.Nombre_Discapacidad, d.Tipo, d.Descripcion
    FROM DETALLE_DISCAPACIDAD dd, DISCAPACIDAD d
    WHERE dd.ID_Discapacidad = d.ID_Discapacidad
    AND dd.ID_Menor = @id

INSERT INTO M_DESAPARECIDO (Nombres, Apellido_P, Apellido_M, CI, Fecha_Nacimiento, Genero, Nacionalidad, Estatura, Senas_Particulares, Fotografia, Fecha_Desaparicion, ID_Caso)
    VALUES (@nombres, @paterno, @materno, @ci, @nacimiento, @genero, @nacionalidad, @estatura, @senas, @foto, @desaparicion, @idcaso);
    SELECT SCOPE_IDENTITY()

UPDATE M_DESAPARECIDO SET Nombres = @nombres, Apellido_P = @paterno, Apellido_M = @materno, Fecha_Nacimiento = @nacimiento, Genero = @genero, Nacionalidad = @nacionalidad, Estatura = @estatura, Senas_Particulares = @senas, Fotografia = @foto, Fecha_Desaparicion = @desaparicion, ID_Caso = @idcaso
    WHERE CI = @ci

DELETE
    FROM DETALLE_DISCAPACIDAD
    WHERE ID_Menor = @menor

DELETE
    FROM M_DESAPARECIDO
    WHERE ID_Menor = @menor
```

### FrmCaso

```sql
SELECT ID_Menor, Nombres + ' ' + Apellido_P AS Nombre
    FROM M_DESAPARECIDO

SELECT ID_Denunciante, Nombre + ' ' + Apellido_P AS Nombre
    FROM DENUNCIANTE

SELECT ID_Personal, Nombres + ' ' + ApellidoP AS Nombre
    FROM PERSONAL
    WHERE Estado = 'Activo'

SELECT c.Nro_Caso AS Numero, m.Nombres + ' ' + m.Apellido_P AS Menor, d.Nombre + ' ' + d.Apellido_P AS Denunciante, m.Fecha_Desaparicion AS FechaDesap, e.Nombre_Estado AS Estado, p.Nombres + ' ' + p.ApellidoP AS Encargado
    FROM CASO c
    LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso
    LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso
    LEFT JOIN DENUNCIANTE d ON d.ID_Denunciante = r.ID_Denunciante
    LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso
    LEFT JOIN PERSONAL p ON p.ID_Personal = en.ID_Personal
    LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado
    WHERE (c.Nro_Caso LIKE @buscar OR m.Nombres LIKE @buscar OR d.Nombre LIKE @buscar)
    AND (@estado = 'Todos' OR e.Nombre_Estado = @estado)

SELECT ID_Caso
    FROM CASO
    WHERE Nro_Caso = @nro

UPDATE M_DESAPARECIDO SET ID_Caso = NULL
    WHERE ID_Caso = @id

DELETE
    FROM REPORTA
    WHERE ID_Caso = @id

DELETE
    FROM ENCARGADO
    WHERE ID_Caso = @id

UPDATE M_DESAPARECIDO SET ID_Caso = @id, Fecha_Desaparicion = @fecha
    WHERE ID_Menor = @menor

INSERT INTO REPORTA (ID_Denunciante, ID_Caso, Hora, Lugar, Fecha_de_Reporte)
    VALUES (@den, @id, @hora, @lugar, @fecha)

INSERT INTO ENCARGADO (ID_Personal, ID_Caso)
    VALUES (@per, @id)

SELECT ID_Estado
    FROM ESTADO_CASO
    WHERE Nombre_Estado = @nombre

INSERT INTO CASO (Nro_Caso, Relato, Fecha_Caso, Lugar_D, ID_Estado, Departamento)
    VALUES (@nro, @relato, @fecha, @lugar, @estado, @departamento)

UPDATE CASO SET Relato = @relato, Fecha_Caso = @fecha, Lugar_D = @lugar, ID_Estado = @estado, Departamento = @departamento
    WHERE ID_Caso = @id

DELETE
    FROM CASO
    WHERE ID_Caso = @id

SELECT c.Nro_Caso, c.Relato, c.Fecha_Caso, c.Lugar_D, e.Nombre_Estado, c.Departamento, m.ID_Menor, m.Fecha_Desaparicion, r.ID_Denunciante, en.ID_Personal
    FROM CASO c
    LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado
    LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso
    LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso
    LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso
    WHERE c.Nro_Caso = @nro
```

### FrmConsulta

```sql
SELECT m.ID_Menor AS ID, m.Nombres, m.Apellido_P + ' ' + ISNULL(m.Apellido_M, '') AS Apellidos, DATEDIFF(YEAR, m.Fecha_Nacimiento, GETDATE()) AS Edad, m.Genero, d.Tipo, d.Nombre_Discapacidad AS Discapacidad, m.Fecha_Desaparicion AS FechaDesap, c.Nro_Caso AS Caso
    FROM M_DESAPARECIDO m
    JOIN DETALLE_DISCAPACIDAD dd ON dd.ID_Menor = m.ID_Menor
    JOIN DISCAPACIDAD d ON d.ID_Discapacidad = dd.ID_Discapacidad
    LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso
    WHERE (m.Nombres LIKE @buscar OR m.Apellido_P LIKE @buscar OR d.Nombre_Discapacidad LIKE @buscar)
    AND (@tipo = 'Todas' OR d.Tipo = @tipo)

SELECT m.ID_Menor AS ID, m.Nombres, m.Apellido_P + ' ' + ISNULL(m.Apellido_M, '') AS Apellidos, DATEDIFF(YEAR, m.Fecha_Nacimiento, GETDATE()) AS Edad, m.Genero, m.Fecha_Desaparicion AS FechaDesap, c.Nro_Caso AS Caso
    FROM M_DESAPARECIDO m
    LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso
    WHERE m.Nombres LIKE @buscar OR m.Apellido_P LIKE @buscar OR m.CI LIKE @buscar
```

### FrmReportes

```sql
SELECT ID_Personal, Nombres + ' ' + ApellidoP AS Nombre, Cargo
    FROM PERSONAL
    WHERE Estado = 'Activo'

SELECT c.ID_Caso, c.Nro_Caso
    FROM CASO c
    JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado
    WHERE e.Nombre_Estado <> 'En_investigacion'

-- 1. Casos por Estado
SELECT e.Nombre_Estado, COUNT(*)
    FROM CASO c
    JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado
    WHERE c.Fecha_Caso BETWEEN @desde AND @hasta
    AND e.Nombre_Estado IN ('En_investigacion', 'Resuelto', 'Cerrado', 'Archivado')
    GROUP BY e.Nombre_Estado

-- 2. Casos por Unidad (unidad del personal encargado del caso)
SELECT ISNULL(p.Unidad, 'Sin unidad'), COUNT(*)
    FROM CASO c
    JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso
    JOIN PERSONAL p ON p.ID_Personal = en.ID_Personal
    WHERE c.Fecha_Caso BETWEEN @desde AND @hasta
    GROUP BY p.Unidad

-- 3. Menores por Género
SELECT Genero, COUNT(*)
    FROM M_DESAPARECIDO
    WHERE Fecha_Desaparicion BETWEEN @desde AND @hasta
    GROUP BY Genero

-- 4. Casos por Mes
SELECT CONVERT(VARCHAR(7), Fecha_Caso, 120), COUNT(*)
    FROM CASO
    WHERE Fecha_Caso BETWEEN @desde AND @hasta
    GROUP BY CONVERT(VARCHAR(7), Fecha_Caso, 120)
    ORDER BY CONVERT(VARCHAR(7), Fecha_Caso, 120)

SELECT e.Nombre_Estado
    FROM CASO c
    JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado
    WHERE c.ID_Caso = @id

SELECT ID_Estado
    FROM ESTADO_CASO
    WHERE Nombre_Estado = @nombre

UPDATE CASO SET ID_Estado = @estado
    WHERE ID_Caso = @id
```

## Reporte en PDF (iTextSharp 5.5.13.3)

El botón IMPRIMIR / EXPORTAR PDF de FrmReportes usa la librería **iTextSharp 5.5.13.3** (NO iText 7: es otra librería, con otros nombres).
En `FrmReportes.cs` van estos tres using: `System.IO`, `iTextSharp.text` e `iTextSharp.text.pdf`.
El PDF se guarda en el Escritorio como `ReporteEstadisticoSIRAT_fecha_hora.pdf`.

Si Visual Studio marca errores en `BaseColor`, `FontFactory`, `Element`, `Document`, `PdfPTable`..., es porque falta el DLL. Pasos:

1. Descomprimir el ZIP completo (no abrirlo desde adentro del ZIP) y abrir `SIRAT.sln` con internet.
2. Clic derecho en "Solución SIRAT" > **Restaurar paquetes NuGet**. Debe aparecer la carpeta `packages\iTextSharp.5.5.13.3` al lado de `SIRAT.sln`.
3. Si sigue igual: Herramientas > Administrador de paquetes NuGet > **Administrar paquetes NuGet para la solución**.
   - Pestaña **Instalados**: desinstalar `itext7` / `itext.*` / `BouncyCastle` / `Portable.itextsharp` si estuvieran, y también `iTextSharp` si aparece pero la referencia tiene triángulo amarillo.
   - Pestaña **Examinar**: buscar `iTextSharp`, elegir el que se llama exactamente **iTextSharp**, tildar el proyecto **SIRAT**, versión **5.5.13.3**, **Instalar** y **Aceptar**.
   - Alternativa por consola (Herramientas > Administrador de paquetes NuGet > Consola): `Install-Package iTextSharp -Version 5.5.13.3 -ProjectName SIRAT`
4. Comprobar: Explorador de soluciones > SIRAT > **Referencias** > debe verse `itextsharp` sin triángulo amarillo.
5. Compilar > **Limpiar solución** y después **Recompilar solución**.

Si la referencia sigue con triángulo amarillo o no aparece:
1. Referencias > clic derecho en `itextsharp` > **Quitar**.
2. Referencias > clic derecho > **Agregar referencia...** > **Examinar...** > botón **Examinar...** y elegir `itextsharp.dll` dentro de `packages\iTextSharp.5.5.13.3\lib` (carpeta que está al lado de `SIRAT.sln`) > **Agregar** > **Aceptar**.
3. Clic en `itextsharp` y en Propiedades dejar **Copiar localmente = True**.
4. Quitar cualquier referencia `itext.*` (iText 7) que haya quedado.
5. Limpiar y Recompilar la solución.
