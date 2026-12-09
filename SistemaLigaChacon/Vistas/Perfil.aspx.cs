using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Globalization;
using SistemaLigaChacon.Datos;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Vistas
{
    public partial class Perfil : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirSesion(this)) return;
            Form.Enctype = "multipart/form-data";
            fuFotoPerfil.Attributes["onchange"] =
                "document.getElementById('" + btnGuardarFoto.ClientID + "').click();";
            if (!IsPostBack) CargarPerfil();
        }

        private void CargarPerfil()
        {
            int usuarioId;
            if (!Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId))
            {
                Session.Clear();
                Response.Redirect(ResolveUrl("~/Vistas/Acceso.aspx"), true);
                return;
            }

            try
            {
                DataTable perfil = UsuarioRepository.ObtenerPerfil(usuarioId);
                if (perfil.Rows.Count == 0)
                {
                    MostrarMensaje("No se encontraron los datos de esta cuenta.", true);
                    return;
                }

                DataRow cuenta = perfil.Rows[0];
                string nombre = Convert.ToString(cuenta["NombreMostrar"]);
                string usuario = Convert.ToString(cuenta["NombreUsuario"]);
                string correo = cuenta["CorreoElectronico"] == DBNull.Value
                    ? String.Empty
                    : Convert.ToString(cuenta["CorreoElectronico"]);
                litNombreMostrar.Text = Codificar(nombre);
                litUsuario.Text = Codificar(usuario);
                litCorreo.Text = Codificar(String.IsNullOrWhiteSpace(correo) ? "No registrado" : correo);
                litRol.Text = Codificar(Convert.ToString(cuenta["Rol"]));
                litEstado.Text = Codificar(Convert.ToString(cuenta["Estado"]));
                litCreado.Text = Convert.ToDateTime(cuenta["CreadoEn"]).ToLocalTime()
                    .ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("es-HN"));

                string foto = cuenta["AvatarUrl"] == DBNull.Value
                    ? String.Empty
                    : Convert.ToString(cuenta["AvatarUrl"]);
                if (foto.StartsWith("~/Images/Usuarios/", StringComparison.OrdinalIgnoreCase))
                {
                    imgPerfil.ImageUrl = ResolveUrl(foto);
                    imgPerfil.Visible = true;
                    pnlIniciales.Visible = false;
                }
                else
                {
                    imgPerfil.Visible = false;
                    pnlIniciales.Visible = true;
                    lblIniciales.Text = Codificar(ObtenerIniciales(nombre, usuario, correo));
                    string[] colores = { "#167d9a", "#6b4eff", "#c2416c", "#198754", "#b45309", "#2563eb", "#0f766e", "#7c3aed" };
                    pnlIniciales.Style["background-color"] = colores[Math.Abs(usuarioId % colores.Length)];
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudieron cargar los datos del perfil. Ejecuta el script Datos/Actualizar_Perfil_Usuarios.sql en la base de datos y vuelve a intentar.", true);
            }
        }

        protected void btnGuardarFoto_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirSesion(this)) return;
            int usuarioId;
            if (!Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId)) return;

            string rutaGuardada = null;
            bool guardada = false;
            try
            {
                if (!fuFotoPerfil.HasFile)
                    throw new ArgumentException("Selecciona una imagen antes de guardar.");
                string extension = ObtenerExtensionImagen(fuFotoPerfil, out byte[] contenido);
                string carpeta = Server.MapPath("~/Images/Usuarios");
                Directory.CreateDirectory(carpeta);
                string archivo = usuarioId + "_" + Guid.NewGuid().ToString("N") + extension;
                string rutaFisica = Path.Combine(carpeta, archivo);
                File.WriteAllBytes(rutaFisica, contenido);
                rutaGuardada = "~/Images/Usuarios/" + archivo;

                UsuarioRepository.ActualizarFotoPerfil(usuarioId, rutaGuardada);
                guardada = true;
                MostrarMensaje("La foto de perfil se guardo correctamente.", false);
                CargarPerfil();
            }
            catch (ArgumentException ex)
            {
                EliminarFotoSiFallo(rutaGuardada, guardada);
                MostrarMensaje(ex.Message, true);
            }
            catch (Exception)
            {
                EliminarFotoSiFallo(rutaGuardada, guardada);
                MostrarMensaje("No se pudo guardar la foto. Verifica que ejecutaste Datos/Actualizar_Perfil_Usuarios.sql.", true);
            }
        }

        private string ObtenerExtensionImagen(
            System.Web.UI.WebControls.FileUpload archivo,
            out byte[] contenido)
        {
            const int maximo = 3 * 1024 * 1024;
            if (archivo.PostedFile.ContentLength <= 0 || archivo.PostedFile.ContentLength > maximo)
                throw new ArgumentException("La imagen debe pesar mas de 0 y como maximo 3 MB.");

            using (var memoria = new MemoryStream())
            {
                archivo.PostedFile.InputStream.CopyTo(memoria);
                contenido = memoria.ToArray();
            }

            using (var memoria = new MemoryStream(contenido))
            using (var imagen = Image.FromStream(memoria, true, true))
            {
                if (imagen.Width > 4096 || imagen.Height > 4096 ||
                    (long)imagen.Width * imagen.Height > 16000000)
                    throw new ArgumentException("La resolucion maxima permitida es 4096 por 4096 pixeles.");
                if (imagen.RawFormat.Guid == ImageFormat.Jpeg.Guid) return ".jpg";
                if (imagen.RawFormat.Guid == ImageFormat.Png.Guid) return ".png";
                if (imagen.RawFormat.Guid == ImageFormat.Gif.Guid) return ".gif";
                throw new ArgumentException("El formato debe ser JPG, PNG o GIF.");
            }
        }

        private void EliminarFotoSiFallo(string ruta, bool guardada)
        {
            if (guardada || String.IsNullOrWhiteSpace(ruta)) return;
            string fisica = Server.MapPath(ruta);
            if (File.Exists(fisica)) File.Delete(fisica);
        }

        private static string ObtenerIniciales(string nombreMostrar, string usuario, string correo)
        {
            string fuente = !String.IsNullOrWhiteSpace(nombreMostrar) ? nombreMostrar :
                (!String.IsNullOrWhiteSpace(usuario) ? usuario : correo);
            if (fuente.Contains("@")) fuente = fuente.Substring(0, fuente.IndexOf('@'));
            var palabras = new StringBuilder();
            var iniciales = new StringBuilder(2);
            foreach (char c in fuente.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (!Char.IsLetterOrDigit(c))
                {
                    if (palabras.Length > 0 && iniciales.Length < 2)
                    {
                        iniciales.Append(Char.ToUpperInvariant(palabras[0]));
                        palabras.Clear();
                    }
                    continue;
                }
                palabras.Append(c);
            }
            if (palabras.Length > 0 && iniciales.Length < 2)
                iniciales.Append(Char.ToUpperInvariant(palabras[0]));
            if (iniciales.Length == 1 && palabras.Length > 1)
                iniciales.Append(Char.ToUpperInvariant(palabras[1]));
            return iniciales.Length == 0 ? "U" : iniciales.ToString();
        }

        private static string Codificar(string valor)
        {
            return System.Web.HttpUtility.HtmlEncode(valor ?? String.Empty);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.RequerirSesion(this)) return;

            int usuarioId;
            if (!Int32.TryParse(Convert.ToString(Session["UsuarioId"]), out usuarioId))
            {
                Session.Clear();
                Response.Redirect(ResolveUrl("~/Vistas/Acceso.aspx"), true);
                return;
            }

            if (!String.Equals(txtNueva.Text, txtConfirmar.Text, StringComparison.Ordinal))
            {
                MostrarMensaje("La nueva contrasena y su confirmacion no coinciden.", true);
                return;
            }

            try
            {
                UsuarioRepository.CambiarContrasena(usuarioId, txtActual.Text, txtNueva.Text);
                BitacoraRepository.Registrar(usuarioId, "CAMBIAR_CONTRASENA", "Usuario", usuarioId,
                    "Contrasena cambiada desde el perfil.", Request.UserHostAddress);
                txtActual.Text = String.Empty;
                txtNueva.Text = String.Empty;
                txtConfirmar.Text = String.Empty;
                MostrarMensaje("La contrasena se actualizo correctamente.", false);
            }
            catch (ArgumentException ex)
            {
                MostrarMensaje(ex.Message, true);
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo actualizar la contrasena. Intenta de nuevo.", true);
            }
        }

        private void MostrarMensaje(string mensaje, bool error)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = error
                ? "alert alert-danger d-block"
                : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
