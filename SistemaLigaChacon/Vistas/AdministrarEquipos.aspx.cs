using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Data.SqlClient;
using SistemaLigaChacon.Datos;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Vistas
{
    public partial class AdministrarEquipos : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirGestionEquipo(this)) return;

            if (!IsPostBack)
            {
                CargarCategorias();
                CargarEquipos();
                CargarEquiposParaPlantilla();
            }
        }

        protected void ddlFiltroCategoria_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ddlCategoria.SelectedValue = ddlFiltroCategoria.SelectedValue;
            CargarEquipos();
            CargarEquiposParaPlantilla();
        }

        protected void ddlEquipoPlantilla_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            CargarPlantilla();
        }

        protected void gvEquipos_RowDataBound(
            object sender,
            System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow) return;
            var datos = e.Row.DataItem as DataRowView;
            if (datos == null) return;
            e.Row.CssClass = (e.Row.CssClass + " fila-equipo-editable").Trim();
            e.Row.Attributes["title"] = "Toca esta fila para editar el equipo";
            e.Row.Attributes["data-equipo-id"] = Convert.ToString(datos["EquipoId"]);
            e.Row.Attributes["data-competencia-id"] = Convert.ToString(datos["CompetenciaId"]);
            e.Row.Attributes["data-categoria"] = Convert.ToString(datos["Categoria"]);
            e.Row.Attributes["data-codigo"] = Convert.ToString(datos["Codigo"]);
            e.Row.Attributes["data-nombre"] = Convert.ToString(datos["Nombre"]);
            e.Row.Attributes["data-representante"] = Convert.ToString(datos["Representante"]);
            e.Row.Attributes["data-telefono"] = Convert.ToString(datos["Telefono"]);
            e.Row.Attributes["data-estado"] = Convert.ToString(datos["Estado"]);
        }

        protected void btnCrear_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirGestionEquipo(this)) return;
            if (!SeguridadWeb.EsSuperadministrador(Session)) { MostrarMensaje("Solo el superadministrador puede crear equipos.", true); return; }

            int competenciaId;
            if (!Int32.TryParse(ddlCategoria.SelectedValue, out competenciaId))
            {
                MostrarMensaje(
                    "No hay una competencia activa para seleccionar.",
                    true);
                return;
            }

            string imagenGuardada = null;
            bool equipoCreado = false;
            try
            {
                string logoUrl = GuardarOValidarEscudo(out imagenGuardada);
                EquiposAdministracionRepository.CrearEquipo(
                    txtCodigo.Text,
                    txtNombre.Text,
                    txtRepresentante.Text,
                    txtTelefono.Text,
                    logoUrl,
                    competenciaId,
                    ddlEstadoNuevo.SelectedValue);
                equipoCreado = true;

                txtCodigo.Text = String.Empty;
                txtNombre.Text = String.Empty;
                txtRepresentante.Text = String.Empty;
                txtTelefono.Text = String.Empty;
                ddlEstadoNuevo.SelectedValue = "ACTIVO";

                MostrarMensaje("El equipo se agrego a la competencia.", false);
                CargarEquipos();
                CargarEquiposParaPlantilla();
                ClientScript.RegisterStartupScript(GetType(), "cerrarModalEquipo",
                    "var modal=document.getElementById('modalEquipo');if(modal)bootstrap.Modal.getOrCreateInstance(modal).hide();", true);
            }
            catch (ArgumentException ex)
            {
                BorrarImagenSiFallo(imagenGuardada, equipoCreado);
                MostrarMensaje(ex.Message, true);
            }
            catch (Exception)
            {
                BorrarImagenSiFallo(imagenGuardada, equipoCreado);
                MostrarMensaje(
                    "No se pudo agregar el equipo. Revisa si el codigo o el " +
                    "nombre ya existen, o si la competencia ya tiene 12 equipos.",
                    true);
            }
        }

        protected void btnGuardarEdicion_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirGestionEquipo(this)) return;

            int equipoId;
            int competenciaId;
            if (!Int32.TryParse(hfEquipoEditarId.Value, out equipoId) ||
                !Int32.TryParse(hfCompetenciaEquipo.Value, out competenciaId))
            {
                MostrarMensaje("Selecciona un equipo de la lista antes de guardar.", true);
                return;
            }

            string imagenGuardada = null;
            bool guardado = false;
            try
            {
                if (SeguridadWeb.EsRepresentante(Session) && !UsuarioRepository.RepresentanteEsEquipo(Convert.ToInt32(Session["UsuarioId"]), equipoId))
                    throw new ArgumentException("Solo puedes editar tu equipo asignado.");
                string logoUrl = GuardarOValidarEscudo(fuLogoEditar, out imagenGuardada);
                EquiposAdministracionRepository.ActualizarContactoEquipo(
                    equipoId, competenciaId, txtCodigoEditar.Text, txtNombreEditar.Text,
                    txtRepresentanteEditar.Text, txtTelefonoEditar.Text, logoUrl,
                    ddlEstadoEditar.SelectedValue);
                guardado = true;
                hfEquipoEditarId.Value = String.Empty;
                hfCompetenciaEquipo.Value = String.Empty;
                MostrarMensaje("Se actualizaron los datos del equipo.", false);
                CargarEquipos();
                CargarEquiposParaPlantilla();
                ClientScript.RegisterStartupScript(GetType(), "ocultarEdicionEquipo",
                    "var panel=document.getElementById('panelEditarEquipo');if(panel)panel.style.display='none';", true);
            }
            catch (ArgumentException ex)
            {
                BorrarImagenSiFallo(imagenGuardada, guardado);
                MostrarMensaje(ex.Message, true);
                ClientScript.RegisterStartupScript(GetType(), "mostrarEdicionEquipo",
                    "var panel=document.getElementById('panelEditarEquipo');if(panel)panel.style.display='block';", true);
            }
            catch (Exception)
            {
                BorrarImagenSiFallo(imagenGuardada, guardado);
                MostrarMensaje("No se pudieron guardar los cambios. Revisa que el codigo no este asignado a otro equipo.", true);
                ClientScript.RegisterStartupScript(GetType(), "mostrarEdicionEquipo",
                    "var panel=document.getElementById('panelEditarEquipo');if(panel)panel.style.display='block';", true);
            }
        }

        // Guarda el escudo seleccionado desde el dispositivo despues de validar el archivo.
        private string GuardarOValidarEscudo(out string rutaGuardada)
        {
            return GuardarOValidarEscudo(fuLogo, out rutaGuardada);
        }

        private string GuardarOValidarEscudo(
            System.Web.UI.WebControls.FileUpload carga,
            out string rutaGuardada)
        {
            rutaGuardada = null;
            if (!carga.HasFile)
                return null;

            const int tamanoMaximo = 3 * 1024 * 1024;
            if (carga.PostedFile.ContentLength <= 0 ||
                carga.PostedFile.ContentLength > tamanoMaximo)
            {
                throw new ArgumentException(
                    "La imagen debe pesar mas de 0 y como maximo 3 MB.");
            }

            byte[] contenido;
            using (var memoria = new MemoryStream())
            {
                carga.PostedFile.InputStream.CopyTo(memoria);
                contenido = memoria.ToArray();
            }

            string extension;
            using (var memoria = new MemoryStream(contenido))
            using (var imagen = Image.FromStream(memoria, true, true))
            {
                if (imagen.Width > 4096 || imagen.Height > 4096 ||
                    (long)imagen.Width * imagen.Height > 16000000)
                {
                    throw new ArgumentException(
                        "La resolucion maxima del escudo es 4096 por 4096 pixeles.");
                }

                if (imagen.RawFormat.Guid == ImageFormat.Jpeg.Guid)
                    extension = ".jpg";
                else if (imagen.RawFormat.Guid == ImageFormat.Png.Guid)
                    extension = ".png";
                else if (imagen.RawFormat.Guid == ImageFormat.Gif.Guid)
                    extension = ".gif";
                else
                    throw new ArgumentException(
                        "El formato debe ser JPG, PNG o GIF.");
            }

            string carpeta = Server.MapPath("~/Images/Equipos");
            Directory.CreateDirectory(carpeta);

            string nombreArchivo = Guid.NewGuid().ToString("N") + extension;
            string rutaFisica = Path.Combine(carpeta, nombreArchivo);
            File.WriteAllBytes(rutaFisica, contenido);

            rutaGuardada = "~/Images/Equipos/" + nombreArchivo;
            return rutaGuardada;
        }

        private void BorrarImagenSiFallo(string rutaRelativa, bool equipoCreado)
        {
            if (equipoCreado || String.IsNullOrWhiteSpace(rutaRelativa)) return;

            string rutaFisica = Server.MapPath(rutaRelativa);
            if (File.Exists(rutaFisica))
                File.Delete(rutaFisica);
        }

        protected void btnAgregarJugador_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirGestionEquipo(this)) return;

            int inscripcionEquipoId;
            short dorsal;
            short? dorsalOpcional = null;
            if (!Int32.TryParse(
                    ddlEquipoPlantilla.SelectedValue,
                    out inscripcionEquipoId) ||
                (txtDorsal.Text.Trim().Length > 0 &&
                    (!Int16.TryParse(txtDorsal.Text, out dorsal) ||
                     dorsal < 1 || dorsal > 99)))
            {
                MostrarMensaje(
                    "Selecciona un equipo. El dorsal debe ser de 1 a 99.",
                    true);
                return;
            }

            if (txtDorsal.Text.Trim().Length > 0)
            {
                Int16.TryParse(txtDorsal.Text, out dorsal);
                dorsalOpcional = dorsal;
            }

            try
            {
                if (SeguridadWeb.EsRepresentante(Session) && !UsuarioRepository.RepresentanteEsDelEquipo(Convert.ToInt32(Session["UsuarioId"]), inscripcionEquipoId))
                    throw new ArgumentException("Solo puedes agregar jugadores a tu equipo asignado.");
                EquiposAdministracionRepository.AgregarJugador(
                    txtNombresJugador.Text,
                    txtApellidosJugador.Text,
                    dorsalOpcional,
                    inscripcionEquipoId);

                txtNombresJugador.Text = String.Empty;
                txtApellidosJugador.Text = String.Empty;
                txtDorsal.Text = String.Empty;
                MostrarMensaje("El jugador se agrego a la plantilla.", false);
                CargarPlantilla();
            }
            catch (ArgumentException ex)
            {
                MostrarMensaje(ex.Message, true);
            }
            catch (SqlException ex)
            {
                MostrarMensaje(ex.Number == 50014
                    ? "Ese dorsal ya está registrado en este equipo. Elige otro número."
                    : "No se pudo agregar el jugador a la plantilla.", true);
            }
            catch (Exception)
            {
                MostrarMensaje(
                    "No se pudo agregar el jugador a la plantilla.",
                    true);
            }
        }

        private void CargarCategorias()
        {
            DataTable categorias =
                EquiposAdministracionRepository.ObtenerCategoriasActivas();
            ddlCategoria.DataSource = categorias;
            ddlCategoria.DataTextField = "Descripcion";
            ddlCategoria.DataValueField = "CompetenciaId";
            ddlCategoria.DataBind();
            ddlFiltroCategoria.DataSource = categorias;
            ddlFiltroCategoria.DataTextField = "Descripcion";
            ddlFiltroCategoria.DataValueField = "CompetenciaId";
            ddlFiltroCategoria.DataBind();
            btnCrear.Enabled = categorias.Rows.Count > 0;
        }

        private void CargarEquipos()
        {
            int competenciaId;
            if (!Int32.TryParse(ddlFiltroCategoria.SelectedValue, out competenciaId))
            {
                gvEquipos.DataSource = null;
                gvEquipos.DataBind();
                return;
            }

            DataTable equipos = EquiposAdministracionRepository.ObtenerEquipos(competenciaId);
            if (SeguridadWeb.EsRepresentante(Session)) { var vista = new DataView(equipos); vista.RowFilter = "EquipoId = " + Convert.ToInt32(Session["EquipoId"]); gvEquipos.DataSource = vista; }
            else gvEquipos.DataSource = equipos;
            gvEquipos.DataBind();
        }

        private void CargarEquiposParaPlantilla()
        {
            int competenciaId;
            if (!Int32.TryParse(ddlFiltroCategoria.SelectedValue, out competenciaId))
            {
                ddlEquipoPlantilla.Items.Clear();
                gvPlantilla.DataSource = null;
                gvPlantilla.DataBind();
                return;
            }

            DataTable inscripciones = EquiposAdministracionRepository.ObtenerInscripcionesEquipo(competenciaId, SeguridadWeb.EsRepresentante(Session) ? Convert.ToInt32(Session["EquipoId"]) : 0);
            ddlEquipoPlantilla.DataSource = inscripciones;
            ddlEquipoPlantilla.DataTextField = "Nombre";
            ddlEquipoPlantilla.DataValueField = "InscripcionEquipoId";
            ddlEquipoPlantilla.DataBind();
            CargarPlantilla();
        }

        private void CargarPlantilla()
        {
            int inscripcionEquipoId;
            if (!Int32.TryParse(
                ddlEquipoPlantilla.SelectedValue,
                out inscripcionEquipoId))
            {
                gvPlantilla.DataSource = null;
                gvPlantilla.DataBind();
                return;
            }

            if (SeguridadWeb.EsRepresentante(Session) && !UsuarioRepository.RepresentanteEsDelEquipo(Convert.ToInt32(Session["UsuarioId"]), inscripcionEquipoId))
            {
                gvPlantilla.DataSource = null; gvPlantilla.DataBind();
                return;
            }

            gvPlantilla.DataSource =
                EquiposAdministracionRepository
                    .ObtenerPlantilla(inscripcionEquipoId);
            gvPlantilla.DataBind();
        }

        private void MostrarMensaje(string texto, bool error)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = error
                ? "alert alert-danger d-block"
                : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
