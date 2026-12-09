using System;
using System.Web;

namespace SistemaLigaChacon.Vistas
{
    public partial class Error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int codigo = ObtenerCodigo();
            string titulo;
            string detalle;
            switch (codigo)
            {
                case 400:
                    titulo = "Solicitud no valida";
                    detalle = "No pudimos entender la solicitud. Revisa el enlace e intenta de nuevo.";
                    break;
                case 401:
                    titulo = "Necesitas iniciar sesion";
                    detalle = "Inicia sesion con una cuenta autorizada para ver este contenido.";
                    break;
                case 403:
                    titulo = "Acceso denegado";
                    detalle = "Tu cuenta no tiene permiso para acceder a esta pagina.";
                    break;
                case 404:
                    titulo = "No encontramos esta pagina";
                    detalle = "El enlace puede estar escrito de forma incorrecta o la pagina ya no existe.";
                    break;
                case 408:
                    titulo = "La solicitud tardo demasiado";
                    detalle = "La conexion demoro mas de lo esperado. Intenta cargar la pagina otra vez.";
                    break;
                case 503:
                    titulo = "Servicio temporalmente no disponible";
                    detalle = "Estamos teniendo dificultades para atender la solicitud. Vuelve a intentarlo pronto.";
                    break;
                default:
                    titulo = "Ocurrio un error";
                    detalle = "No pudimos completar la solicitud. Intenta de nuevo o vuelve al inicio.";
                    break;
            }

            litCodigo.Text = codigo.ToString();
            litTitulo.Text = HttpUtility.HtmlEncode(titulo);
            litDetalle.Text = HttpUtility.HtmlEncode(detalle);
            Response.StatusCode = codigo;
            Response.TrySkipIisCustomErrors = true;
            Server.ClearError();
        }

        private int ObtenerCodigo()
        {
            int codigo;
            if (Int32.TryParse(Request.QueryString["code"], out codigo) && codigo >= 400 && codigo <= 599)
                return codigo;

            Exception error = Server.GetLastError();
            HttpException httpError = error as HttpException;
            return httpError == null ? 500 : httpError.GetHttpCode();
        }
    }
}
