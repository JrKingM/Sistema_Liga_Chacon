using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaLigaChacon.Datos
{
    public static class BitacoraRepository
    {
        public static void Registrar(int? usuarioId, string accion, string entidad,
            int? entidadId, string detalle, string direccionIp)
        {
            const string sql = @"INSERT dbo.BitacoraAdministrativa
    (UsuarioId, Accion, Entidad, EntidadId, Detalle, DireccionIP)
VALUES (@UsuarioId,@Accion,@Entidad,@EntidadId,@Detalle,@IP);";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = (object)usuarioId ?? DBNull.Value;
                cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 40).Value = accion;
                cmd.Parameters.Add("@Entidad", SqlDbType.VarChar, 40).Value = entidad;
                cmd.Parameters.Add("@EntidadId", SqlDbType.Int).Value = (object)entidadId ?? DBNull.Value;
                cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, 500).Value = (object)detalle ?? DBNull.Value;
                cmd.Parameters.Add("@IP", SqlDbType.VarChar, 45).Value =
                    String.IsNullOrWhiteSpace(direccionIp) ? (object)DBNull.Value : direccionIp.Substring(0, Math.Min(45, direccionIp.Length));
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable ObtenerRecientes(int limite)
        {
            const string sql = @"SELECT TOP (@Limite) b.CreadoEn, u.NombreMostrar, b.Accion,
       b.Entidad, b.EntidadId, b.Detalle, b.DireccionIP
FROM dbo.BitacoraAdministrativa b
LEFT JOIN dbo.Usuarios u ON u.UsuarioId=b.UsuarioId
ORDER BY b.BitacoraId DESC;";
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Limite", SqlDbType.Int).Value = Math.Max(1, Math.Min(500, limite));
                da.Fill(tabla);
            }
            return tabla;
        }
    }
}
