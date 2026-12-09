using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Datos
{
    public static class CampeonRepository
    {
        private static readonly object Sync = new object();

        public static DataTable ObtenerTemporadasDisponibles()
        {
            const string sql = @"SELECT Nombre FROM dbo.Temporadas ORDER BY TemporadaId DESC;";
            var tabla = new DataTable();
            using (var conexion = ConexionBD.CrearConexion())
            using (var adaptador = new SqlDataAdapter(sql, conexion))
                adaptador.Fill(tabla);
            return tabla;
        }

        public static DataTable ObtenerEquiposParticipantes(string temporada, string categoria)
        {
            const string sql = @"
SELECT ei.InscripcionEquipoId, e.Nombre
FROM dbo.EquipoInscripciones ei
INNER JOIN dbo.Equipos e ON e.EquipoId = ei.EquipoId
INNER JOIN dbo.Competencias c ON c.CompetenciaId = ei.CompetenciaId
INNER JOIN dbo.Temporadas t ON t.TemporadaId = c.TemporadaId
INNER JOIN dbo.Categorias ca ON ca.CategoriaId = c.CategoriaId
WHERE t.Nombre = @Temporada
  AND ca.Nombre = @Categoria
  AND ei.Estado = 'ACTIVO'
  AND e.Estado = 'ACTIVO'
ORDER BY e.Nombre;";
            var tabla = new DataTable();
            using (var conexion = ConexionBD.CrearConexion())
            using (var comando = new SqlCommand(sql, conexion))
            using (var adaptador = new SqlDataAdapter(comando))
            {
                comando.Parameters.Add("@Temporada", SqlDbType.NVarChar, 40).Value = temporada;
                comando.Parameters.Add("@Categoria", SqlDbType.NVarChar, 30).Value = categoria;
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        private static string Archivo
        {
            get
            {
                var carpeta = HttpContext.Current.Server.MapPath("~/App_Data");
                Directory.CreateDirectory(carpeta);
                return Path.Combine(carpeta, "Campeones.json");
            }
        }

        public static IList<CampeonTemporada> ObtenerTodos()
        {
            lock (Sync)
            {
                var archivo = Archivo;
                if (!File.Exists(archivo)) return new List<CampeonTemporada>();

                var json = File.ReadAllText(archivo);
                var registros = new JavaScriptSerializer().Deserialize<List<CampeonTemporada>>(json);
                return (registros ?? new List<CampeonTemporada>())
                    .OrderByDescending(x => x.ArchivadoUtc)
                    .ToList();
            }
        }

        public static bool Agregar(CampeonTemporada campeon)
        {
            lock (Sync)
            {
                var archivo = Archivo;
                var registros = new List<CampeonTemporada>();
                if (File.Exists(archivo))
                {
                    var guardados = new JavaScriptSerializer().Deserialize<List<CampeonTemporada>>(File.ReadAllText(archivo));
                    if (guardados != null) registros.AddRange(guardados);
                }

                if (registros.Any(x => x.Temporada == campeon.Temporada && x.Categoria == campeon.Categoria))
                    return false;

                registros.Add(campeon);
                var serializador = new JavaScriptSerializer();
                var temporal = archivo + ".tmp";
                File.WriteAllText(temporal, serializador.Serialize(registros));
                if (File.Exists(archivo)) File.Replace(temporal, archivo, null);
                else File.Move(temporal, archivo);
                return true;
            }
        }
    }
}
