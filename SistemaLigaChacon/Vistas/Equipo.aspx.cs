using System;
using System.Data;
using SistemaLigaChacon.Logica;
using SistemaLigaChacon.Datos;

namespace SistemaLigaChacon.Vistas
{
    public partial class Equipo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            string codigo = (Request.QueryString["codigo"] ?? String.Empty).Trim();
            if (codigo.Length == 0 || codigo.Length > 10)
            {
                pnlNoEncontrado.Visible = true;
                return;
            }

            try
            {
                DataTable ficha = LigaRepository.ObtenerFichaEquipo(codigo);
                if (ficha.Rows.Count == 0)
                {
                    pnlNoEncontrado.Visible = true;
                    return;
                }

                DataRow equipo = ficha.Rows[0];
                int equipoId = Convert.ToInt32(equipo["EquipoId"]);
                Page.Title = Convert.ToString(equipo["Nombre"]) + " | Liga Arnaldo Chacon Soto";
                Page.MetaDescription = "Datos publicos de " + Convert.ToString(equipo["Nombre"]) + " en la Liga Arnaldo Chacon Soto.";
                litNombre.Text = Server.HtmlEncode(Convert.ToString(equipo["Nombre"]));
                litCategoria.Text = Server.HtmlEncode(Convert.ToString(equipo["Categoria"]));
                imgEscudo.ImageUrl = String.IsNullOrWhiteSpace(Convert.ToString(equipo["LogoUrl"]))
                    ? ResolveUrl("~/Images/Logo Liga.jpeg")
                    : ResolveUrl(Convert.ToString(equipo["LogoUrl"]));

                int usuarioId;
                Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId);
                bool puedeParticipar = SeguridadWeb.EsUsuario(Session);
                bool esAdministrador = SeguridadWeb.EsAdministrador(Session);
                pnlValorarEquipo.Visible = puedeParticipar;
                pnlComentarEquipo.Visible = puedeParticipar;
                pnlIniciarSesionValoracion.Visible = !puedeParticipar;
                litAccesoValoracion.Text = esAdministrador
                    ? "Solo las cuentas de usuario pueden valorar y comentar equipos."
                    : "Inicia sesion para valorar o comentar este equipo.";
                lnkAccesoValoracion.Visible = !esAdministrador;
                string urlEquipo = ResolveUrl("~/Vistas/Equipo.aspx?codigo=" + Server.UrlEncode(codigo));
                lnkAccesoValoracion.NavigateUrl = ResolveUrl("~/Vistas/Acceso.aspx") +
                    "?returnUrl=" + Server.UrlEncode(urlEquipo);
                DataRow valoracion = ValoracionRepository.ObtenerResumen(equipoId, puedeParticipar ? usuarioId : 0);
                if (valoracion != null)
                {
                    litPromedioValoracion.Text = Convert.ToDecimal(valoracion["Promedio"]).ToString("0.0");
                    litCantidadValoraciones.Text = Convert.ToString(valoracion["Cantidad"]);
                    if (puedeParticipar && valoracion["MiValoracion"] != DBNull.Value)
                        rblValoracion.SelectedValue = Convert.ToString(valoracion["MiValoracion"]);
                }
                CargarComentarios(equipoId);

                MostrarDato(equipo, "FechaFundacion", litFundacion, rowFundacion);
                MostrarDato(equipo, "ColoresUniforme", litColores, rowColores);
                MostrarDato(equipo, "DelegadoPropietario", litDelegado, rowDelegado);
                MostrarDato(equipo, "DelegadoSuplente", litSuplente, rowSuplente);
                MostrarDato(equipo, "Presidente", litPresidente, rowPresidente);
                MostrarDato(equipo, "DirectorTecnico", litTecnico, rowTecnico);
                pnlDatosPendientes.Visible = rowFundacion.Visible == false &&
                    rowColores.Visible == false && rowDelegado.Visible == false &&
                    rowSuplente.Visible == false && rowPresidente.Visible == false &&
                    rowTecnico.Visible == false;
                pnlFicha.Visible = true;
            }
            catch (Exception)
            {
                lblError.Text = "No se pudo cargar la ficha del club. Ejecuta el script de actualizacion de informacion publica de equipos y verifica la conexion a la base de datos.";
                lblError.Visible = true;
            }
        }

        protected void btnGuardarValoracion_Click(object sender, EventArgs e)
        {
            int usuarioId;
            if (!SeguridadWeb.EsUsuario(Session) ||
                !Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId))
            {
                MostrarMensajeValoracion("Inicia sesion con una cuenta de usuario para valorar este equipo.", true);
                return;
            }

            int puntuacion;
            if (!Int32.TryParse(rblValoracion.SelectedValue, out puntuacion))
            {
                MostrarMensajeValoracion("Selecciona de 1 a 5 estrellas.", true);
                return;
            }

            string codigo = (Request.QueryString["codigo"] ?? String.Empty).Trim();
            try
            {
                DataTable ficha = LigaRepository.ObtenerFichaEquipo(codigo);
                if (ficha.Rows.Count == 0) throw new InvalidOperationException();
                ValoracionRepository.Guardar(Convert.ToInt32(ficha.Rows[0]["EquipoId"]), usuarioId, puntuacion);
                lblValoracionMensaje.Text = "Gracias, tu valoracion quedo guardada.";
                lblValoracionMensaje.CssClass = "small text-success";
                lblValoracionMensaje.Visible = true;
                CargarFichaEquipo(codigo);
            }
            catch (ArgumentException ex)
            {
                MostrarMensajeValoracion(ex.Message, true);
            }
            catch (Exception)
            {
                MostrarMensajeValoracion("No se pudo guardar la valoracion. Intenta de nuevo.", true);
            }
        }

        protected void btnGuardarComentario_Click(object sender, EventArgs e)
        {
            int usuarioId;
            if (!SeguridadWeb.EsUsuario(Session) ||
                !Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId))
            {
                MostrarMensajeComentario("Inicia sesion con una cuenta de usuario para comentar este equipo.", true);
                return;
            }

            string codigo = (Request.QueryString["codigo"] ?? String.Empty).Trim();
            try
            {
                DataTable ficha = LigaRepository.ObtenerFichaEquipo(codigo);
                if (ficha.Rows.Count == 0) throw new InvalidOperationException();
                int equipoId = Convert.ToInt32(ficha.Rows[0]["EquipoId"]);
                ValoracionRepository.GuardarComentario(equipoId, usuarioId, txtComentarioEquipo.Text);
                txtComentarioEquipo.Text = String.Empty;
                MostrarMensajeComentario("Tu comentario se publico correctamente.", false);
                CargarComentarios(equipoId);
            }
            catch (ArgumentException ex)
            {
                MostrarMensajeComentario(ex.Message, true);
            }
            catch (Exception)
            {
                MostrarMensajeComentario("No se pudo publicar el comentario. Intenta de nuevo.", true);
            }
        }

        private void MostrarMensajeValoracion(string mensaje, bool error)
        {
            lblValoracionMensaje.Text = Server.HtmlEncode(mensaje);
            lblValoracionMensaje.CssClass = error ? "small text-danger" : "small text-success";
            lblValoracionMensaje.Visible = true;
        }

        private void MostrarMensajeComentario(string mensaje, bool error)
        {
            lblComentarioMensaje.Text = Server.HtmlEncode(mensaje);
            lblComentarioMensaje.CssClass = error ? "small d-block mt-2 text-danger" : "small d-block mt-2 text-success";
            lblComentarioMensaje.Visible = true;
        }

        private void CargarComentarios(int equipoId)
        {
            DataTable comentarios = ValoracionRepository.ObtenerComentarios(equipoId);
            rptComentarios.DataSource = comentarios;
            rptComentarios.DataBind();
            pnlComentariosVacios.Visible = comentarios.Rows.Count == 0;
        }

        private void CargarFichaEquipo(string codigo)
        {
            // Recarga el agregado y la seleccion propia sin repetir la ficha completa.
            DataTable ficha = LigaRepository.ObtenerFichaEquipo(codigo);
            if (ficha.Rows.Count == 0) return;
            int usuarioId;
            if (!Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId)) return;
            DataRow resumen = ValoracionRepository.ObtenerResumen(Convert.ToInt32(ficha.Rows[0]["EquipoId"]), usuarioId);
            if (resumen == null) return;
            litPromedioValoracion.Text = Convert.ToDecimal(resumen["Promedio"]).ToString("0.0");
            litCantidadValoraciones.Text = Convert.ToString(resumen["Cantidad"]);
            if (resumen["MiValoracion"] != DBNull.Value)
                rblValoracion.SelectedValue = Convert.ToString(resumen["MiValoracion"]);
        }

        private static void MostrarDato(DataRow equipo, string columna,
            System.Web.UI.WebControls.Literal literal,
            System.Web.UI.WebControls.WebControl fila)
        {
            string valor = Convert.ToString(equipo[columna]);
            fila.Visible = !String.IsNullOrWhiteSpace(valor);
            literal.Text = fila.Visible ? System.Web.HttpUtility.HtmlEncode(valor) : String.Empty;
        }
    }
}
