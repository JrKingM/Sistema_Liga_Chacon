using System;
using SistemaLigaChacon.Datos;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Vistas
{
    public partial class AdministrarUsuarios : System.Web.UI.Page
    {
        // La clave de ViewState se liga a la sesion actual para evitar reuso.
        protected void Page_Init(object sender, EventArgs e) { ViewStateUserKey = Session.SessionID; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirSesion(this)) return;
            if (!SeguridadWeb.EsSuperadministrador(Session) && !SeguridadWeb.EsAdministrador(Session)) { SeguridadWeb.RequerirSuperadministrador(this); return; }
            // Solo agrega el atributo HTML para impedir el autocompletado; los
            // controles WebForms siguen aceptando los valores del postback.
            txtUsuario.Attributes["readonly"] = "readonly";
            txtContrasena.Attributes["readonly"] = "readonly";
            if (!IsPostBack)
            {
                bool super = SeguridadWeb.EsSuperadministrador(Session);
                ddlRol.Items.Clear();
                if (super) { ddlRol.Items.Add(new System.Web.UI.WebControls.ListItem("Administrador", "ADMINISTRADOR")); ddlRol.Items.Add(new System.Web.UI.WebControls.ListItem("Usuario", "USUARIO")); }
                ddlRol.Items.Add(new System.Web.UI.WebControls.ListItem("Representante", "REPRESENTANTE"));
                ddlEquipoCuenta.DataSource = UsuarioRepository.ObtenerEquiposCuenta(); ddlEquipoCuenta.DataTextField="Nombre"; ddlEquipoCuenta.DataValueField="EquipoId"; ddlEquipoCuenta.DataBind();
                ddlEquipoCuenta.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecciona equipo", "0"));
                CargarUsuarios();
            }
        }

        protected void btnCrear_Click(object sender, EventArgs e)
        {
            // Se comprueba el permiso otra vez al guardar, no solo al cargar.
            bool super = SeguridadWeb.EsSuperadministrador(Session), admin = SeguridadWeb.EsAdministrador(Session);
            if (!super && !admin) { SeguridadWeb.RequerirSuperadministrador(this); return; }
            try
            {
                if (!super && ddlRol.SelectedValue != "REPRESENTANTE") throw new ArgumentException("El administrador solo puede crear representantes.");
                int usuarioCreadoId = UsuarioRepository.CrearUsuario(
                    txtNombre.Text,
                    txtUsuario.Text,
                    txtContrasena.Text,
                    ddlRol.SelectedValue, txtCorreoCuenta.Text.Trim(),
                    ddlRol.SelectedValue == "REPRESENTANTE" ? Convert.ToInt32(ddlEquipoCuenta.SelectedValue) : 0);
                BitacoraRepository.Registrar(
                    Convert.ToInt32(Session["UsuarioId"]), "CREAR_USUARIO", "Usuario", usuarioCreadoId,
                    "Usuario " + txtUsuario.Text.Trim() + "; rol " + ddlRol.SelectedValue,
                    Request.UserHostAddress);
                txtContrasena.Text = String.Empty;
                MostrarMensaje("Cuenta creada correctamente.", false);
                CargarUsuarios();
            }
            catch (ArgumentException ex) { MostrarMensaje(ex.Message, true); }
            catch (Exception) { MostrarMensaje("No se pudo crear la cuenta. Revisa que el usuario no exista y que la base este disponible.", true); }
        }

        private void CargarUsuarios()
        {
            // La consulta devuelve las cuentas para mostrarlas en la grilla.
            try
            {
                var usuarios = UsuarioRepository.ObtenerUsuarios();
                if (!SeguridadWeb.EsSuperadministrador(Session))
                {
                    var vista = new System.Data.DataView(usuarios); vista.RowFilter = "Rol = 'Representante'"; gvUsuarios.DataSource = vista;
                    ddlRol.Items.Clear(); ddlRol.Items.Add(new System.Web.UI.WebControls.ListItem("Representante", "REPRESENTANTE"));
                }
                else gvUsuarios.DataSource = usuarios;
                gvUsuarios.DataBind();
                gvBitacora.Visible = SeguridadWeb.EsSuperadministrador(Session);
                if (gvBitacora.Visible) { gvBitacora.DataSource = BitacoraRepository.ObtenerRecientes(100); gvBitacora.DataBind(); }
            }
            catch (Exception) { MostrarMensaje("No se pudo cargar la lista o la bitacora. Ejecuta el script de actualizacion de seguridad.", true); }
        }

        protected void gvUsuarios_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CambiarEstado" && e.CommandName != "Eliminar" && e.CommandName != "GuardarCorreo") return;
            if (!SeguridadWeb.EsSuperadministrador(Session) && !SeguridadWeb.EsAdministrador(Session)) return;
            int row = Convert.ToInt32(e.CommandArgument), id = Convert.ToInt32(gvUsuarios.DataKeys[row].Values["UsuarioId"]);
            bool activo = Convert.ToBoolean(gvUsuarios.DataKeys[row].Values["Activo"]);
            try
            {
                if (e.CommandName == "Eliminar")
                {
                    if (!SeguridadWeb.EsSuperadministrador(Session)) { MostrarMensaje("Solo el superadministrador puede eliminar cuentas.", true); return; }
                    UsuarioRepository.EliminarCuenta(id);
                }
                else if (e.CommandName == "GuardarCorreo")
                {
                    var fila = gvUsuarios.Rows[row];
                    var correo = (System.Web.UI.WebControls.TextBox)fila.FindControl("txtCorreoFila");
                    UsuarioRepository.ActualizarCorreoCuenta(id, correo.Text, SeguridadWeb.EsSuperadministrador(Session));
                    MostrarMensaje("Correo de seguridad actualizado.", false);
                }
                else UsuarioRepository.CambiarEstadoCuenta(id, !activo, SeguridadWeb.EsSuperadministrador(Session));
                CargarUsuarios();
            }
            catch { MostrarMensaje("No se pudo cambiar el estado de la cuenta.", true); }
        }

        private void MostrarMensaje(string texto, bool error)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = error ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
