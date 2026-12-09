using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaLigaChacon.Datos
{
    public static class ValoracionRepository
    {
        public static DataRow ObtenerResumen(int equipoId, int usuarioId)
        {
            const string sql = @"SELECT CAST(COALESCE(AVG(CAST(Puntuacion AS DECIMAL(4,2))),0) AS DECIMAL(4,2)) AS Promedio,
       COUNT(*) AS Cantidad,
       (SELECT Puntuacion FROM dbo.ValoracionesEquipos WHERE EquipoId=@EquipoId AND UsuarioId=@UsuarioId) AS MiValoracion
FROM dbo.ValoracionesEquipos WHERE EquipoId=@EquipoId;";
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                da.Fill(tabla);
            }
            return tabla.Rows.Count > 0 ? tabla.Rows[0] : null;
        }

        public static void Guardar(int equipoId, int usuarioId, int puntuacion)
        {
            if (equipoId <= 0 || usuarioId <= 0)
                throw new ArgumentException("Inicia sesion para valorar este equipo.");
            if (puntuacion < 1 || puntuacion > 5)
                throw new ArgumentException("Selecciona una valoracion de 1 a 5 estrellas.");

            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE UsuarioId=@UsuarioId AND Activo=1 AND Rol='USUARIO')
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50121, 'Solo las cuentas de usuario pueden valorar equipos.', 1;
END;
IF NOT EXISTS (
    SELECT 1 FROM dbo.Equipos e
    WHERE e.EquipoId=@EquipoId AND e.Estado='ACTIVO'
      AND EXISTS (SELECT 1 FROM dbo.EquipoInscripciones ei
                  WHERE ei.EquipoId=e.EquipoId AND ei.Estado='ACTIVO'))
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50120, 'Este equipo no esta disponible para valorar.', 1;
END;

UPDATE dbo.ValoracionesEquipos WITH (UPDLOCK, SERIALIZABLE)
SET Puntuacion=@Puntuacion, ActualizadoEn=SYSUTCDATETIME()
WHERE EquipoId=@EquipoId AND UsuarioId=@UsuarioId;
IF @@ROWCOUNT=0
    INSERT dbo.ValoracionesEquipos (UsuarioId,EquipoId,Puntuacion)
    VALUES (@UsuarioId,@EquipoId,@Puntuacion);
COMMIT TRANSACTION;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add("@Puntuacion", SqlDbType.TinyInt).Value = puntuacion;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable ObtenerComentarios(int equipoId)
        {
            const string sql = @"SELECT TOP (50) c.Comentario, u.NombreMostrar, c.CreadoEn
FROM dbo.ComentariosEquipos c
INNER JOIN dbo.Usuarios u ON u.UsuarioId=c.UsuarioId
WHERE c.EquipoId=@EquipoId
ORDER BY c.CreadoEn DESC, c.ComentarioId DESC;";
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                da.Fill(tabla);
            }
            return tabla;
        }

        public static void GuardarComentario(int equipoId, int usuarioId, string comentario)
        {
            comentario = (comentario ?? String.Empty).Trim();
            if (equipoId <= 0 || usuarioId <= 0)
                throw new ArgumentException("Inicia sesion para comentar este equipo.");
            if (comentario.Length == 0 || comentario.Length > 500)
                throw new ArgumentException("Escribe un comentario de hasta 500 caracteres.");

            const string sql = @"
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE UsuarioId=@UsuarioId AND Activo=1 AND Rol='USUARIO')
    THROW 50122, 'Solo las cuentas de usuario pueden comentar equipos.', 1;
IF NOT EXISTS (
    SELECT 1 FROM dbo.Equipos e
    WHERE e.EquipoId=@EquipoId AND e.Estado='ACTIVO'
      AND EXISTS (SELECT 1 FROM dbo.EquipoInscripciones ei
                  WHERE ei.EquipoId=e.EquipoId AND ei.Estado='ACTIVO'))
    THROW 50123, 'Este equipo no esta disponible para comentar.', 1;
INSERT dbo.ComentariosEquipos (UsuarioId, EquipoId, Comentario)
VALUES (@UsuarioId, @EquipoId, @Comentario);";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                cmd.Parameters.Add("@Comentario", SqlDbType.NVarChar, 500).Value = comentario;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
