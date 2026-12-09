using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace SistemaLigaChacon.Datos
{
    /// <summary>Registra clubes y los inscribe en la competencia activa.</summary>
    public static class EquiposAdministracionRepository
    {
        public static DataTable ObtenerCategoriasActivas()
        {
            const string sql = @"
WITH CompetenciasVigentes AS (
    SELECT c.CompetenciaId, ca.Nombre AS Descripcion,
           ROW_NUMBER() OVER (
               PARTITION BY ca.CategoriaId
               ORDER BY t.TemporadaId DESC, c.CompetenciaId DESC) AS Orden
    FROM dbo.Competencias c
    INNER JOIN dbo.Categorias ca ON ca.CategoriaId = c.CategoriaId
    INNER JOIN dbo.Temporadas t ON t.TemporadaId = c.TemporadaId
    WHERE c.Estado <> 'FINALIZADA'
      AND t.Estado <> 'FINALIZADA'
      AND ca.Nombre IN (N'Mayor', N'Intermedia')
)
SELECT CompetenciaId, Descripcion
FROM CompetenciasVigentes
WHERE Orden = 1
ORDER BY CASE Descripcion WHEN N'Mayor' THEN 1 ELSE 2 END;";

            return Consultar(sql, null);
        }

        public static DataTable ObtenerEquipos(int competenciaId)
        {
            const string sql = @"
SELECT e.EquipoId, e.Codigo, e.Nombre, e.Representante, e.Telefono,
       ei.Estado, c.Nombre AS Categoria, co.CompetenciaId
FROM dbo.Equipos e
INNER JOIN dbo.EquipoInscripciones ei ON ei.EquipoId = e.EquipoId
INNER JOIN dbo.Competencias co ON co.CompetenciaId = ei.CompetenciaId
INNER JOIN dbo.Categorias c ON c.CategoriaId = co.CategoriaId
WHERE co.CompetenciaId = @CompetenciaId
ORDER BY e.Nombre;";

            return Consultar(sql, comando =>
                comando.Parameters.Add("@CompetenciaId", SqlDbType.Int)
                    .Value = competenciaId);
        }

        public static void ActualizarContactoEquipo(
            int equipoId,
            int competenciaId,
            string codigo,
            string nombre,
            string representante,
            string telefono,
            string logoUrl,
            string estado)
        {
            if (equipoId <= 0 || competenciaId <= 0)
                throw new ArgumentException("Selecciona un equipo valido.");
            if (estado != "ACTIVO" && estado != "INACTIVO")
                throw new ArgumentException("Selecciona un estado valido.");
            if (String.IsNullOrWhiteSpace(codigo) || codigo.Trim().Length > 10)
                throw new ArgumentException("El codigo debe tener entre 1 y 10 caracteres.");
            if (String.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 120)
                throw new ArgumentException("El nombre del equipo es obligatorio.");
            if (!String.IsNullOrWhiteSpace(representante) && representante.Trim().Length > 120)
                throw new ArgumentException("El representante no puede superar 120 caracteres.");
            if (!String.IsNullOrWhiteSpace(telefono) && telefono.Trim().Length > 30)
                throw new ArgumentException("El telefono no puede superar 30 caracteres.");

            const string sql = @"
UPDATE e
SET Codigo = @Codigo,
    Nombre = @Nombre,
    Representante = @Representante,
    LogoUrl = COALESCE(@LogoUrl, LogoUrl),
    Telefono = @Telefono
FROM dbo.Equipos e
WHERE e.EquipoId = @EquipoId
  AND EXISTS (SELECT 1 FROM dbo.EquipoInscripciones ei
              WHERE ei.EquipoId = e.EquipoId
                AND ei.CompetenciaId = @CompetenciaId);
IF @@ROWCOUNT <> 1
    THROW 50013, 'No se encontro una inscripcion para actualizar.', 1;

UPDATE dbo.EquipoInscripciones
SET Estado = @Estado
WHERE EquipoId = @EquipoId AND CompetenciaId = @CompetenciaId;

UPDATE dbo.Equipos SET Estado = @Estado WHERE EquipoId = @EquipoId;";

            using (var conexion = ConexionBD.CrearConexion())
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                comando.Parameters.Add("@CompetenciaId", SqlDbType.Int).Value = competenciaId;
                comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 10).Value = codigo.Trim().ToUpperInvariant();
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = nombre.Trim();
                comando.Parameters.Add("@Representante", SqlDbType.NVarChar, 120)
                    .Value = TextoONull(representante);
                comando.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30)
                    .Value = TextoONull(telefono);
                comando.Parameters.Add("@LogoUrl", SqlDbType.NVarChar, 260)
                    .Value = TextoONull(logoUrl);
                comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static DataTable ObtenerInscripcionesEquipo(int competenciaId, int equipoId = 0)
        {
            const string sql = @"
SELECT ei.InscripcionEquipoId, e.Nombre
FROM dbo.EquipoInscripciones ei
INNER JOIN dbo.Equipos e ON e.EquipoId = ei.EquipoId
INNER JOIN dbo.Competencias co ON co.CompetenciaId = ei.CompetenciaId
WHERE co.CompetenciaId = @CompetenciaId
  AND (@EquipoId=0 OR e.EquipoId=@EquipoId)
  AND ei.Estado = 'ACTIVO'
  AND e.Estado = 'ACTIVO'
ORDER BY e.Nombre;";

            return Consultar(sql, comando =>
            {
                comando.Parameters.Add("@CompetenciaId", SqlDbType.Int).Value = competenciaId;
                comando.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
            });
        }

        public static DataTable ObtenerPlantilla(int inscripcionEquipoId)
        {
            const string sql = @"
SELECT j.Nombres, j.Apellidos, ij.Dorsal
FROM dbo.InscripcionesJugadores ij
INNER JOIN dbo.Jugadores j ON j.JugadorId = ij.JugadorId
WHERE ij.InscripcionEquipoId = @InscripcionEquipoId
  AND ij.Estado = 'ACTIVO'
  AND j.Estado = 'ACTIVO'
ORDER BY ij.Dorsal, j.Apellidos, j.Nombres;";

            return Consultar(sql, comando =>
                comando.Parameters.Add("@InscripcionEquipoId", SqlDbType.Int)
                    .Value = inscripcionEquipoId);
        }

        public static void AgregarJugador(
            string nombres,
            string apellidos,
            short? dorsal,
            int inscripcionEquipoId)
        {
            if (String.IsNullOrWhiteSpace(nombres) || nombres.Trim().Length > 80)
                throw new ArgumentException("Escribe los nombres del jugador.");
            if (String.IsNullOrWhiteSpace(apellidos) || apellidos.Trim().Length > 100)
                throw new ArgumentException("Escribe los apellidos del jugador.");

            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF @Dorsal IS NOT NULL AND EXISTS (
    SELECT 1
    FROM dbo.InscripcionesJugadores WITH (UPDLOCK, HOLDLOCK)
    WHERE InscripcionEquipoId = @InscripcionEquipoId
      AND Dorsal = @Dorsal)
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50014, 'El dorsal ya esta registrado en este equipo.', 1;
END;

INSERT dbo.Jugadores (Nombres, Apellidos)
VALUES (@Nombres, @Apellidos);

DECLARE @JugadorId INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.InscripcionesJugadores
    (InscripcionEquipoId, JugadorId, Dorsal)
SELECT @InscripcionEquipoId, @JugadorId, @Dorsal
WHERE EXISTS (
    SELECT 1
    FROM dbo.EquipoInscripciones ei
    INNER JOIN dbo.Equipos e ON e.EquipoId = ei.EquipoId
    WHERE ei.InscripcionEquipoId = @InscripcionEquipoId
      AND ei.Estado = 'ACTIVO'
      AND e.Estado = 'ACTIVO');

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50012, 'El equipo ya no esta activo en la competencia.', 1;
END;

COMMIT TRANSACTION;";

            using (var conexion = ConexionBD.CrearConexion())
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80)
                    .Value = nombres.Trim();
                comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100)
                    .Value = apellidos.Trim();
                comando.Parameters.Add("@Dorsal", SqlDbType.SmallInt).Value =
                    (object)dorsal ?? DBNull.Value;
                comando.Parameters.Add("@InscripcionEquipoId", SqlDbType.Int)
                    .Value = inscripcionEquipoId;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public static void CrearEquipo(
            string codigo,
            string nombre,
            string representante,
            string telefono,
            string logoUrl,
            int competenciaId,
            string estado)
        {
            if (String.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 120)
                throw new ArgumentException("El nombre del equipo es obligatorio.");
            if (estado != "ACTIVO" && estado != "INACTIVO")
                throw new ArgumentException("Selecciona un estado valido.");

            bool codigoAutomatico = String.IsNullOrWhiteSpace(codigo);
            string codigoFinal = codigoAutomatico
                ? GenerarCodigoDesdeNombre(nombre)
                : codigo.Trim().ToUpperInvariant();
            if (codigoFinal.Length > 10)
                throw new ArgumentException("El codigo debe tener como maximo 10 caracteres.");

            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @CodigoFinal VARCHAR(10) = @Codigo;
IF @CodigoAutomatico = 1
BEGIN
    DECLARE @Sufijo INT = 2;
    WHILE EXISTS (SELECT 1 FROM dbo.Equipos WITH (UPDLOCK, HOLDLOCK)
                  WHERE Codigo = @CodigoFinal)
    BEGIN
        DECLARE @TextoSufijo VARCHAR(10) = CONVERT(VARCHAR(10), @Sufijo);
        SET @CodigoFinal = LEFT(@Codigo, 10 - LEN(@TextoSufijo)) + @TextoSufijo;
        SET @Sufijo = @Sufijo + 1;
    END;
END
ELSE IF EXISTS (SELECT 1 FROM dbo.Equipos WITH (UPDLOCK, HOLDLOCK)
                WHERE Codigo = @CodigoFinal)
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50014, 'Ese codigo de equipo ya esta en uso.', 1;
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.Competencias co WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN dbo.Temporadas t ON t.TemporadaId = co.TemporadaId
    WHERE co.CompetenciaId = @CompetenciaId
  AND co.Estado <> 'FINALIZADA'
  AND t.Estado <> 'FINALIZADA')
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50010, 'No existe una competencia activa para esa categoria y temporada.', 1;
END;

IF (SELECT COUNT(*)
    FROM dbo.EquipoInscripciones WITH (UPDLOCK, HOLDLOCK)
    WHERE CompetenciaId = @CompetenciaId
      AND Estado = 'ACTIVO') >= 12 AND @Estado = 'ACTIVO'
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50011, 'La competencia ya tiene el maximo de 12 equipos.', 1;
END;

INSERT dbo.Equipos (Codigo, Nombre, Representante, Telefono, LogoUrl, Estado)
VALUES (@CodigoFinal, @Nombre, @Representante, @Telefono, @LogoUrl, @Estado);

DECLARE @EquipoId INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.EquipoInscripciones (CompetenciaId, EquipoId, Estado)
VALUES (@CompetenciaId, @EquipoId, @Estado);

COMMIT TRANSACTION;";

            using (var conexion = ConexionBD.CrearConexion())
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 10)
                    .Value = codigoFinal;
                comando.Parameters.Add("@CodigoAutomatico", SqlDbType.Bit)
                    .Value = codigoAutomatico;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120)
                    .Value = nombre.Trim();
                comando.Parameters.Add("@Representante", SqlDbType.NVarChar, 120)
                    .Value = TextoONull(representante);
                comando.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30)
                    .Value = TextoONull(telefono);
                comando.Parameters.Add("@LogoUrl", SqlDbType.NVarChar, 260)
                    .Value = TextoONull(logoUrl);
                comando.Parameters.Add("@CompetenciaId", SqlDbType.Int)
                    .Value = competenciaId;
                comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10)
                    .Value = estado;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        private static object TextoONull(string valor)
        {
            return String.IsNullOrWhiteSpace(valor)
                ? (object)DBNull.Value
                : valor.Trim();
        }

        private static string GenerarCodigoDesdeNombre(string nombre)
        {
            string normalizado = nombre.Trim().Normalize(NormalizationForm.FormD);
            var codigo = new StringBuilder(10);
            var palabra = new StringBuilder();

            Action agregarPalabra = () =>
            {
                if (palabra.Length == 0 || codigo.Length >= 10) return;
                int caracteres = palabra.Length <= 2 ? palabra.Length : 1;
                for (int i = 0; i < caracteres && codigo.Length < 10; i++)
                    codigo.Append(palabra[i]);
                palabra.Clear();
            };

            foreach (char caracter in normalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caracter) == UnicodeCategory.NonSpacingMark)
                    continue;
                if (!Char.IsLetterOrDigit(caracter))
                {
                    agregarPalabra();
                    continue;
                }

                palabra.Append(Char.ToUpperInvariant(caracter));
            }
            agregarPalabra();

            if (codigo.Length == 0)
                throw new ArgumentException("Escribe un nombre con letras o numeros para generar el codigo automaticamente.");

            return codigo.ToString();
        }

        private static DataTable Consultar(
            string sql,
            Action<SqlCommand> agregarParametros)
        {
            var tabla = new DataTable();
            using (var conexion = ConexionBD.CrearConexion())
            using (var comando = new SqlCommand(sql, conexion))
            using (var adaptador = new SqlDataAdapter(comando))
            {
                if (agregarParametros != null)
                    agregarParametros(comando);

                adaptador.Fill(tabla);
            }

            return tabla;
        }
    }
}
