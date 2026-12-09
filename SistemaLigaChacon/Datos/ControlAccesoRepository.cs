using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace SistemaLigaChacon.Datos
{
    /// <summary>Limita intentos repetidos por cuenta y direccion de red.</summary>
    public static class ControlAccesoRepository
    {
        private const short MaximoIntentos = 5;

        public static bool EstaBloqueado(string identificador, string direccionIp)
        {
            const string sql = @"SELECT BloqueadoHasta
FROM dbo.AccesoIntentos
WHERE IdentificadorHash=@Hash AND DireccionIP=@IP;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AgregarLlaves(cmd, identificador, direccionIp);
                cn.Open();
                object valor = cmd.ExecuteScalar();
                return valor != null && valor != DBNull.Value &&
                    Convert.ToDateTime(valor) > DateTime.UtcNow;
            }
        }

        public static void RegistrarFallo(string identificador, string direccionIp)
        {
            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @Ahora DATETIME2(0)=SYSUTCDATETIME();
DECLARE @Intentos SMALLINT, @Bloqueado DATETIME2(0);
SELECT @Intentos=Intentos, @Bloqueado=BloqueadoHasta
FROM dbo.AccesoIntentos WITH (UPDLOCK,HOLDLOCK)
WHERE IdentificadorHash=@Hash AND DireccionIP=@IP;

IF @Intentos IS NULL
    INSERT dbo.AccesoIntentos (IdentificadorHash,DireccionIP,Intentos,BloqueadoHasta,UltimoIntento)
    VALUES (@Hash,@IP,1,NULL,@Ahora);
ELSE IF @Bloqueado IS NULL OR @Bloqueado <= @Ahora
BEGIN
    IF @Bloqueado IS NOT NULL
        UPDATE dbo.AccesoIntentos
        SET Intentos=1, BloqueadoHasta=NULL, UltimoIntento=@Ahora
        WHERE IdentificadorHash=@Hash AND DireccionIP=@IP;
    ELSE
    BEGIN
        SET @Intentos=@Intentos+1;
        UPDATE dbo.AccesoIntentos
        SET Intentos=@Intentos,
            BloqueadoHasta=CASE WHEN @Intentos>=@Maximo THEN DATEADD(MINUTE,15,@Ahora) ELSE NULL END,
            UltimoIntento=@Ahora
        WHERE IdentificadorHash=@Hash AND DireccionIP=@IP;
    END
END;
COMMIT TRANSACTION;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AgregarLlaves(cmd, identificador, direccionIp);
                cmd.Parameters.Add("@Maximo", SqlDbType.SmallInt).Value = MaximoIntentos;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void Limpiar(string identificador, string direccionIp)
        {
            const string sql = @"DELETE dbo.AccesoIntentos
WHERE IdentificadorHash=@Hash AND DireccionIP=@IP;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                AgregarLlaves(cmd, identificador, direccionIp);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AgregarLlaves(SqlCommand cmd, string identificador, string direccionIp)
        {
            string limpio = (identificador ?? String.Empty).Trim().ToUpperInvariant();
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(limpio));
                var hex = new StringBuilder(64);
                foreach (byte valor in hash) hex.Append(valor.ToString("x2"));
                cmd.Parameters.Add("@Hash", SqlDbType.Char, 64).Value = hex.ToString();
            }
            string ip = String.IsNullOrWhiteSpace(direccionIp) ? "desconocida" : direccionIp.Trim();
            if (ip.Length > 45) ip = ip.Substring(0, 45);
            cmd.Parameters.Add("@IP", SqlDbType.VarChar, 45).Value = ip;
        }
    }
}
