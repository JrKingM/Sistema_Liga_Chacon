using System;
using System.Data;
using System.Linq;
using SistemaLigaChacon.Datos;

namespace SistemaLigaChacon.Vistas
{
    public partial class PartidosResultados : System.Web.UI.Page
    {
        private string CategoriaSeleccionada
        {
            get
            {
                return String.Equals(Request.QueryString["categoria"], "Intermedia", StringComparison.OrdinalIgnoreCase)
                    ? "Intermedia"
                    : "Mayor";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lnkMayor.NavigateUrl = ResolveUrl("~/Vistas/PartidosResultados.aspx?categoria=Mayor");
            lnkIntermedia.NavigateUrl = ResolveUrl("~/Vistas/PartidosResultados.aspx?categoria=Intermedia");
            lnkMayor.CssClass = CategoriaSeleccionada == "Mayor"
                ? "btn btn-success active"
                : "btn btn-outline-success";
            lnkIntermedia.CssClass = CategoriaSeleccionada == "Intermedia"
                ? "btn btn-success active"
                : "btn btn-outline-success";

            if (!IsPostBack)
            {
                CargarContenido();
            }
        }

        private void CargarContenido()
        {
            try
            {
                // La liga tiene un calendario corto; 100 permite mostrar las 9 jornadas completas.
                DataTable proximos = LigaRepository.ObtenerPartidosProximos(100, CategoriaSeleccionada);
                DataTable resultados = LigaRepository.ObtenerUltimosResultados(100, CategoriaSeleccionada);
                rptProximos.DataSource = proximos;
                rptProximos.DataBind();
                var resultadosPorJornada = resultados.AsEnumerable()
                    .GroupBy(fila => Convert.ToInt32(fila["Jornada"]))
                    .OrderByDescending(grupo => grupo.Key)
                    .Select(grupo => new
                    {
                        Jornada = grupo.Key,
                        Cantidad = grupo.Count(),
                        Partidos = grupo.CopyToDataTable()
                    }).ToList();
                rptResultados.DataSource = resultadosPorJornada;
                rptResultados.DataBind();
                pnlProximosVacio.Visible = proximos.Rows.Count == 0;
                pnlResultadosVacio.Visible = resultados.Rows.Count == 0;
            }
            catch (Exception)
            {
                MostrarError();
            }
        }

        private void MostrarError()
        {
            lblError.Text = "No se pudieron cargar los partidos. Verifica la conexion a la base de datos.";
            lblError.Visible = true;
            pnlProximosVacio.Visible = false;
            pnlResultadosVacio.Visible = false;
        }
    }
}
