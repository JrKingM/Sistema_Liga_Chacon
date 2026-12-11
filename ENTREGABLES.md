# Entregables: prototipo + diccionario de base de datos

Este documento reúne dos entregables de referencia para el sistema **Liga Arnaldo Chacón Soto**.

> **¿Ya existían en el proyecto?**
> No. Antes de este trabajo el repositorio tenía la aplicación (ASP.NET Web Forms) y el script SQL
> (`Datos/Crear_BaseDatos_LigaArnaldoChacon.sql`), pero **no** un diccionario de base de datos ni un
> prototipo visual separado. Estos dos artefactos son nuevos.

## 1. Prototipo de la aplicación

- **Ruta:** `Prototipo/index.html`
- **Cómo abrirlo:** doble clic sobre `index.html` (se abre en el navegador). No requiere servidor.
- **Qué incluye:** una maqueta navegable con el mismo diseño (AdminLTE 4.9.1) y las mismas pantallas
  del sistema:
  - Portal público: Inicio, Posiciones, Partidos y resultados, Equipos, Campeones, Alineaciones.
  - Administración: Administrar equipos, Programar partidos, Sanciones, Usuarios.
- **Interactividad:**
  - El menú lateral cambia de pantalla sin recargar.
  - El selector **"Simular rol"** (arriba a la derecha) muestra u oculta el menú de Administración,
    igual que la seguridad real por roles (`SUPERADMINISTRADOR` / `ADMINISTRADOR` / `USUARIO`).
- **Notas técnicas:**
  - Usa el CSS/JS de AdminLTE **local del proyecto** (`../SistemaLigaChacon/Vistas/css/adminlte.min.css`),
    por lo que se ve igual que la aplicación real.
  - Los escudos reales se representan con el **código del club** (RDY, PSG, etc.) porque las imágenes
    viven en `SistemaLigaChacon/Images/`.
  - Los datos que se muestran (equipos, posiciones, partidos) son de **ejemplo**, tomados de la semilla
    del script SQL.

## 2. Diccionario de base de datos

- **Formatos disponibles:**
  - `Documentacion/Diccionario_BaseDatos_LigaArnaldoChacon.pdf` — listo para imprimir/compartir.
  - `Documentacion/Diccionario_BaseDatos_LigaArnaldoChacon.docx` — editable en Word.
  - `Documentacion/Diccionario_BaseDatos_LigaArnaldoChacon.md` — fuente Markdown.
- **Fuente:** script real **`LigaCS.sql`** (volcado de la base `LigaArnaldoChacon` con SSMS, SQL Server 2022 Express).
- **Qué incluye:**
  - Resumen de las **19 tablas** y **3 vistas** del esquema `dbo`.
  - Diagrama de relaciones en texto.
  - Detalle por tabla: columnas, tipos, nulabilidad, claves (PK/FK/UQ), valores por defecto y reglas CHECK.
  - Definición de las vistas `vw_TablaPosiciones`, `vw_Goleadores`, `vw_ClasificacionPorteros`.
  - Inventario completo de restricciones (**29 FK, 20 UQ, 29 CK, 25 DF**).
  - **Datos reales** existentes: categorías, temporada 2026, competencia de Liga Mayor, los 10 equipos, 9 jornadas, 20 partidos y el usuario administrador.
  - Observaciones y pendientes.
- ⚠️ **Hallazgo importante:** la base real todavía tiene el `CHECK` viejo de `Usuarios.Rol`
  (`JUGADOR/USUARIO/ADMINISTRADOR`, `varchar(15)`). La app espera
  `SUPERADMINISTRADOR/ADMINISTRADOR/USUARIO`, así que falta ejecutar
  `Datos/Actualizar_Roles_LigaArnaldoChacon.sql`.

## 3. Relación con el código existente

| Entregable | Se apoya en |
|------------|-------------|
| Prototipo | `Vistas/*.aspx` y `Vistas/Plantilla.Master` |
| Diccionario | `Datos/Crear_BaseDatos_LigaArnaldoChacon.sql` y `Datos/Actualizar_Roles_LigaArnaldoChacon.sql` |

> El diccionario es un **borrador de referencia**: si se modifica el script SQL, conviene actualizarlo.
