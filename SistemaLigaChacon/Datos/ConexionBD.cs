using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SistemaLigaChacon.Datos
{
    /// <summary>
    /// Punto unico para abrir conexiones a la base LigaArnaldoChacon.
    /// La conexion se controla con LigaBaseDatosHabilitada en Web.config.
    /// </summary>
    public static class ConexionBD
    {
        public static SqlConnection CrearConexion()
        {
            bool habilitada;
            if (!Boolean.TryParse(ConfigurationManager.AppSettings["LigaBaseDatosHabilitada"], out habilitada) || !habilitada)
            {
                throw new InvalidOperationException(
                    "La conexion a la base de datos esta deshabilitada en esta ejecucion.");
            }

            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings["LigaArnaldoChacon"];

            if (configuracion == null || String.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Falta configurar la cadena LigaArnaldoChacon en Web.config.");
            }

            return new SqlConnection(configuracion.ConnectionString);
        }
    }
}
