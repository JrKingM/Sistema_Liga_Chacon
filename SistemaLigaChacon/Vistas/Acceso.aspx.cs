using System;
using SistemaLigaChacon.Datos;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Vistas
{
    public partial class Acceso : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            Session["AccesoInicializado"] = true;
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] != null)
            {
                string inicio = SeguridadWeb.EsSuperadministrador(Session) ? "~/Vistas/AdministrarPartidos.aspx" : SeguridadWeb.EsAdministrador(Session) ? "~/Vistas/AdministrarUsuarios.aspx" : SeguridadWeb.EsRepresentante(Session) ? "~/Vistas/AdministrarEquipos.aspx" : "~/Vistas/Home.aspx";
                Response.Redirect(ResolveUrl(inicio), true);
                return;
            }

            // Readonly se emite como atributo HTML, no como propiedad WebForms,
            // para frenar gestores de claves sin impedir leer el postback.
            txtUsuarioGeneral.Attributes["readonly"] = "readonly";
            txtContrasenaGeneral.Attributes["readonly"] = "readonly";
            txtNuevoUsuario.Attributes["readonly"] = "readonly";
            txtNuevaContrasena.Attributes["readonly"] = "readonly";
            txtConfirmarNuevaContrasena.Attributes["readonly"] = "readonly";

            if (IsPostBack) return;

            try
            {
                bool hayUsuarios = UsuarioRepository.HayUsuarios();
                bool hayAdministrador = hayUsuarios && UsuarioRepository.HayAdministradorActivo();
                pnlRecuperarContrasena.Visible = false;
                pnlRestablecerContrasena.Visible = false;
                pnlConfiguracionInicial.Visible = !UsuarioRepository.HaySuperadministrador();
                pnlLogin.Visible = hayUsuarios;
                btnMostrarRegistro.Visible = hayAdministrador;
                pnlSegundoFactor.Visible = false;

                string token = Request.QueryString["restablecer"];
                if (!String.IsNullOrWhiteSpace(token))
                {
                    pnlLogin.Visible = false;
                    if (UsuarioRepository.TokenRecuperacionValido(token))
                    {
                        hfTokenRecuperacion.Value = token;
                        pnlRestablecerContrasena.Visible = true;
                    }
                    else
                    {
                        pnlLogin.Visible = hayUsuarios;
                        MostrarMensaje("El enlace de recuperacion vencio o ya fue utilizado. Solicita uno nuevo.");
                    }
                }

                if (!UsuarioRepository.HaySuperadministrador())
                {
                    MostrarMensaje("Configura el código inicial en el hosting para crear el primer superadministrador.");
                }
            }
            catch (Exception)
            {
                pnlConfiguracionInicial.Visible = false;
                pnlLogin.Visible = false;
                btnMostrarRegistro.Visible = false;
                MostrarMensaje(
                    "No se pudo consultar la base de datos. Ejecuta las actualizaciones de correo y verifica la conexion.");
            }
        }

        protected void btnCrearAdministrador_Click(object sender, EventArgs e)
        {
            try
            {
                string esperado = System.Configuration.ConfigurationManager.AppSettings["LigaCodigoAdminInicial"];
                string recibido = Request.Form["txtCodigoInicial"];
                if (ControlAccesoRepository.EstaBloqueado("configuracion-inicial", Request.UserHostAddress))
                { MostrarMensaje("Demasiados intentos. Espera 15 minutos antes de volver a intentar."); return; }
                if (String.IsNullOrEmpty(esperado) || !CompararConstante(esperado, recibido))
                { ControlAccesoRepository.RegistrarFallo("configuracion-inicial", Request.UserHostAddress); MostrarMensaje("El código de configuración inicial no es válido."); return; }
                ControlAccesoRepository.Limpiar("configuracion-inicial", Request.UserHostAddress);
                if (!String.Equals(txtNuevaContrasena.Text,
                    txtConfirmarNuevaContrasena.Text, StringComparison.Ordinal))
                {
                    MostrarMensaje("La contrasena y su confirmacion no coinciden.");
                    return;
                }

                UsuarioRepository.CrearPrimerAdministrador(
                    txtNombreMostrar.Text,
                    txtNuevoUsuario.Text,
                    txtCorreoInicial.Text,
                    txtNuevaContrasena.Text);
                txtNuevaContrasena.Text = String.Empty;
                txtConfirmarNuevaContrasena.Text = String.Empty;
                pnlConfiguracionInicial.Visible = false;
                pnlLogin.Visible = true;
                pnlSegundoFactor.Visible = false;
                MostrarMensaje("Superadministrador creado. Inicia sesion con tu usuario o correo.", false);
            }
            catch (ArgumentException ex) { MostrarMensaje(ex.Message); }
            catch (Exception)
            {
                MostrarMensaje("No se pudo crear la cuenta inicial. Verifica el correo y los datos ingresados.");
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            IniciarSesion(txtUsuarioGeneral.Text, txtContrasenaGeneral.Text);
            txtContrasenaGeneral.Text = String.Empty;
        }

        protected void btnMostrarRecuperacion_Click(object sender, EventArgs e)
        {
            pnlLogin.Visible = false;
            pnlSegundoFactor.Visible = false;
            pnlRegistro.Visible = false;
            pnlRecuperarContrasena.Visible = true;
            pnlRestablecerContrasena.Visible = false;
            txtCorreoRecuperar.Text = String.Empty;
        }

        protected void btnVolverDesdeRecuperacion_Click(object sender, EventArgs e)
        {
            pnlRecuperarContrasena.Visible = false;
            pnlSegundoFactor.Visible = false;
            pnlLogin.Visible = true;
        }

        protected void btnSolicitarRecuperacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CorreoRecuperacion.EstaConfigurado)
                {
                    MostrarMensaje("La recuperacion por correo requiere que el administrador configure el servicio SMTP.");
                    return;
                }

                string token = UsuarioRepository.CrearTokenRecuperacion(txtCorreoRecuperar.Text);
                if (!String.IsNullOrWhiteSpace(token))
                {
                    string baseUrl = System.Configuration.ConfigurationManager.AppSettings["LigaUrlBase"].TrimEnd('/');
                    string pagina = ResolveUrl("~/Vistas/Acceso.aspx");
                    string url = baseUrl + pagina + "?restablecer=" + Server.UrlEncode(token);
                    CorreoRecuperacion.EnviarEnlace(txtCorreoRecuperar.Text.Trim(), "", url);
                }
            }
            catch (Exception)
            {
                // Misma respuesta para correos registrados y no registrados.
            }

            MostrarMensaje("Si el correo corresponde a una cuenta activa y el servicio esta disponible, recibiras instrucciones en unos minutos.", false);
            pnlRecuperarContrasena.Visible = true;
            pnlLogin.Visible = false;
            pnlSegundoFactor.Visible = false;
        }

        protected void btnGuardarRestablecimiento_Click(object sender, EventArgs e)
        {
            if (!String.Equals(txtContrasenaRestablecer.Text, txtConfirmarRestablecer.Text, StringComparison.Ordinal))
            {
                MostrarMensaje("Las contrasenas no coinciden.");
                pnlRestablecerContrasena.Visible = true;
                return;
            }

            try
            {
                UsuarioRepository.RestablecerContrasena(
                    hfTokenRecuperacion.Value,
                    txtContrasenaRestablecer.Text,
                    Request.UserHostAddress);
                hfTokenRecuperacion.Value = String.Empty;
                txtContrasenaRestablecer.Text = String.Empty;
                txtConfirmarRestablecer.Text = String.Empty;
                pnlRestablecerContrasena.Visible = false;
                pnlLogin.Visible = true;
                MostrarMensaje("Contrasena actualizada. Ya puedes iniciar sesion.", false);
            }
            catch (ArgumentException ex)
            {
                MostrarMensaje(ex.Message);
                pnlRestablecerContrasena.Visible = true;
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo restablecer la contrasena. Solicita un enlace nuevo.");
                pnlRestablecerContrasena.Visible = false;
                pnlLogin.Visible = true;
            }
        }

        private void IniciarSesion(string identificador, string contrasena)
        {
            try
            {
                string ip = Request.UserHostAddress;
                if (ControlAccesoRepository.EstaBloqueado(identificador, ip))
                { MostrarMensaje("Demasiados intentos. Espera 15 minutos antes de volver a intentar."); return; }
                CuentaUsuario cuenta = UsuarioRepository.Autenticar(identificador, contrasena);
                if (cuenta == null)
                {
                    ControlAccesoRepository.RegistrarFallo(identificador, ip);
                    MostrarMensaje(ControlAccesoRepository.EstaBloqueado(identificador, ip)
                        ? "Demasiados intentos. Espera 15 minutos antes de volver a intentar."
                        : "Usuario, correo o contrasena incorrectos.");
                    return;
                }
                ControlAccesoRepository.Limpiar(identificador, ip);
                bool esAdministrativo = String.Equals(cuenta.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) ||
                    String.Equals(cuenta.Rol, "Superadministrador", StringComparison.OrdinalIgnoreCase);
                Session.Clear();
                Session.Timeout = 20;
                if (esAdministrativo && !String.IsNullOrWhiteSpace(cuenta.CorreoElectronico) && CorreoRecuperacion.EstaSmtpConfigurado)
                {
                    string codigo = UsuarioRepository.CrearCodigoSegundoFactor(cuenta.UsuarioId);
                    CorreoRecuperacion.EnviarCodigoAcceso(cuenta.CorreoElectronico, cuenta.NombreMostrar, codigo);
                    Session["SegundoFactorUsuarioId"] = cuenta.UsuarioId;
                    pnlLogin.Visible = false;
                    pnlSegundoFactor.Visible = true;
                    txtCodigoSegundoFactor.Text = String.Empty;
                    MostrarMensaje("Te enviamos un código de seguridad al correo registrado.", false);
                    return;
                }
                IniciarSesionCompleta(cuenta);
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo completar el acceso. Verifica la conexión y que el correo de seguridad esté configurado.");
            }
        }

        protected void btnVerificarSegundoFactor_Click(object sender, EventArgs e)
        {
            int usuarioId;
            if (!Int32.TryParse(Convert.ToString(Session["SegundoFactorUsuarioId"]), out usuarioId) || usuarioId <= 0)
            { pnlSegundoFactor.Visible = false; pnlLogin.Visible = true; MostrarMensaje("La confirmación venció. Inicia sesión nuevamente."); return; }
            string identificador = "segundo-factor:" + usuarioId;
            string ip = Request.UserHostAddress;
            try
            {
                if (ControlAccesoRepository.EstaBloqueado(identificador, ip))
                { MostrarMensaje("Demasiados intentos. Espera 15 minutos antes de volver a intentar."); pnlSegundoFactor.Visible = true; return; }
                if (!UsuarioRepository.ValidarCodigoSegundoFactor(usuarioId, txtCodigoSegundoFactor.Text.Trim()))
                {
                    ControlAccesoRepository.RegistrarFallo(identificador, ip);
                    MostrarMensaje("El código no es válido o ya venció."); pnlSegundoFactor.Visible = true; return;
                }
                ControlAccesoRepository.Limpiar(identificador, ip);
                CuentaUsuario cuenta = UsuarioRepository.ObtenerCuentaActiva(usuarioId);
                if (cuenta == null || (!String.Equals(cuenta.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) && !String.Equals(cuenta.Rol, "Superadministrador", StringComparison.OrdinalIgnoreCase)))
                { Session.Clear(); pnlSegundoFactor.Visible = false; pnlLogin.Visible = true; MostrarMensaje("La cuenta ya no tiene acceso administrativo."); return; }
                IniciarSesionCompleta(cuenta);
            }
            catch (Exception) { MostrarMensaje("No se pudo verificar el código. Inténtalo nuevamente."); pnlSegundoFactor.Visible = true; }
        }

        protected void btnCancelarSegundoFactor_Click(object sender, EventArgs e)
        {
            int id;
            if (Int32.TryParse(Convert.ToString(Session["SegundoFactorUsuarioId"]), out id))
                UsuarioRepository.CancelarCodigosSegundoFactor(id);
            Session.Clear(); pnlSegundoFactor.Visible = false; pnlLogin.Visible = true; txtCodigoSegundoFactor.Text = String.Empty;
        }

        private void IniciarSesionCompleta(CuentaUsuario cuenta)
        {
            Session.Clear();
            Session["UsuarioId"] = cuenta.UsuarioId;
            Session["NombreMostrar"] = cuenta.NombreMostrar;
            Session["Rol"] = cuenta.Rol;
            Session["EquipoId"] = cuenta.EquipoId;
            Session.Timeout = 20;
            string retorno = Request.QueryString["returnUrl"];
            string inicio = EsRutaLocal(retorno) ? retorno :
                (String.Equals(cuenta.Rol, "Superadministrador", StringComparison.OrdinalIgnoreCase) ? "~/Vistas/AdministrarPartidos.aspx" :
                 String.Equals(cuenta.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) ? "~/Vistas/AdministrarUsuarios.aspx" :
                 String.Equals(cuenta.Rol, "Representante", StringComparison.OrdinalIgnoreCase) ? "~/Vistas/AdministrarEquipos.aspx" : "~/Vistas/Home.aspx");
            Response.Redirect(inicio.StartsWith("~/", StringComparison.Ordinal) ? ResolveUrl(inicio) : inicio, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static bool CompararConstante(string a, string b)
        {
            byte[] x = System.Security.Cryptography.SHA256.Create().ComputeHash(System.Text.Encoding.UTF8.GetBytes(a ?? ""));
            byte[] y = System.Security.Cryptography.SHA256.Create().ComputeHash(System.Text.Encoding.UTF8.GetBytes(b ?? ""));
            int diff = 0; for (int i = 0; i < x.Length; i++) diff |= x[i] ^ y[i]; return diff == 0;
        }

        private static bool EsRutaLocal(string ruta)
        {
            return !String.IsNullOrWhiteSpace(ruta) && ruta.StartsWith("/", StringComparison.Ordinal) &&
                !ruta.StartsWith("//", StringComparison.Ordinal) && ruta.IndexOf('\\') < 0 &&
                ruta.IndexOf('\r') < 0 && ruta.IndexOf('\n') < 0;
        }

        protected void btnMostrarRegistro_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UsuarioRepository.HayAdministradorActivo())
                {
                    MostrarMensaje("El registro de usuarios no esta habilitado.");
                    return;
                }

                pnlLogin.Visible = false;
                pnlRegistro.Visible = true;
                pnlDatosRegistro.Visible = false;
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo verificar el estado de la liga.");
            }
        }

        protected void btnVerificarCorreo_Click(object sender, EventArgs e)
        {
            try
            {
                string correo = txtCorreoRegistro.Text.Trim();
                if (UsuarioRepository.ExisteCorreo(correo))
                {
                    pnlDatosRegistro.Visible = false;
                    pnlRegistro.Visible = false;
                    pnlLogin.Visible = true;
                    MostrarMensaje("Este correo ya tiene una cuenta. Inicia sesion con el correo y tu contrasena.", false);
                    return;
                }

                pnlDatosRegistro.Visible = true;
                MostrarMensaje("No encontramos una cuenta con ese correo. Completa el registro para continuar.", false);
            }
            catch (ArgumentException ex) { MostrarMensaje(ex.Message); }
            catch (Exception)
            {
                MostrarMensaje("No se pudo comprobar el correo. Ejecuta la actualizacion de correo y revisa la conexion.");
            }
        }

        protected void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            pnlDatosRegistro.Visible = true;
            if (!String.Equals(
                    txtContrasenaRegistro.Text,
                    txtConfirmarContrasenaRegistro.Text,
                    StringComparison.Ordinal))
            {
                MostrarMensaje("Las contrasenas no coinciden.");
                return;
            }

            try
            {
                int usuarioCreadoId = UsuarioRepository.CrearUsuarioPublico(
                    txtNombreRegistro.Text,
                    txtCorreoRegistro.Text,
                    txtUsuarioRegistro.Text,
                    txtContrasenaRegistro.Text);
                BitacoraRepository.Registrar(usuarioCreadoId, "REGISTRO_USUARIO", "Usuario", usuarioCreadoId,
                    "Cuenta de usuario creada por registro publico.", Request.UserHostAddress);

                txtContrasenaRegistro.Text = String.Empty;
                txtConfirmarContrasenaRegistro.Text = String.Empty;
                pnlDatosRegistro.Visible = false;
                pnlRegistro.Visible = false;
                pnlLogin.Visible = true;
                MostrarMensaje("Cuenta creada con rol Usuario. Ya puedes iniciar sesion para consultar la liga.", false);
            }
            catch (ArgumentException ex) { MostrarMensaje(ex.Message); }
            catch (Exception)
            {
                MostrarMensaje("No se pudo crear la cuenta. El correo o el usuario podria estar registrado.");
            }
        }

        protected void btnVolverLogin_Click(object sender, EventArgs e)
        {
            pnlDatosRegistro.Visible = false;
            pnlRegistro.Visible = false;
            pnlLogin.Visible = true;
        }

        private void MostrarMensaje(string mensaje, bool error = true)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = error
                ? "alert alert-danger d-block"
                : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
