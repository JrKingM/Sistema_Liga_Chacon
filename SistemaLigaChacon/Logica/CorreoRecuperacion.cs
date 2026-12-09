using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace SistemaLigaChacon.Logica
{
    /// <summary>Envia enlaces de recuperacion a traves del SMTP configurado por el operador.</summary>
    public static class CorreoRecuperacion
    {
        public static bool EstaConfigurado
        {
            get
            {
                return !String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LigaSmtpHost"]) &&
                       !String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LigaCorreoRemitente"]) &&
                       !String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LigaUrlBase"]);
            }
        }

        public static bool EstaSmtpConfigurado
        {
            get
            {
                int puerto;
                return !String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LigaSmtpHost"]) &&
                       !String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["LigaCorreoRemitente"]) &&
                       Int32.TryParse(ConfigurationManager.AppSettings["LigaSmtpPuerto"], out puerto);
            }
        }

        public static void EnviarCodigoAcceso(string correo, string nombre, string codigo)
        {
            string host = ConfigurationManager.AppSettings["LigaSmtpHost"];
            string remitente = ConfigurationManager.AppSettings["LigaCorreoRemitente"];
            string usuario = ConfigurationManager.AppSettings["LigaSmtpUsuario"];
            string clave = ConfigurationManager.AppSettings["LigaSmtpContrasena"];
            int puerto;
            if (!EstaSmtpConfigurado || !Int32.TryParse(ConfigurationManager.AppSettings["LigaSmtpPuerto"], out puerto))
                throw new InvalidOperationException("El correo de seguridad no está configurado.");
            bool ssl = !String.Equals(ConfigurationManager.AppSettings["LigaSmtpSsl"], "false", StringComparison.OrdinalIgnoreCase);
            using (var mensaje = new MailMessage())
            using (var cliente = new SmtpClient(host, puerto))
            {
                mensaje.From = new MailAddress(remitente, "Liga Arnaldo Chacon Soto");
                mensaje.To.Add(new MailAddress(correo));
                mensaje.Subject = "Código de acceso administrativo";
                mensaje.IsBodyHtml = true;
                string saludo = String.IsNullOrWhiteSpace(nombre) ? "Hola" : "Hola " + HttpUtility.HtmlEncode(nombre);
                mensaje.Body = "<p>" + saludo + ",</p><p>Tu código para ingresar es:</p><p style=\"font-size:28px;font-weight:bold;letter-spacing:6px\">" + HttpUtility.HtmlEncode(codigo) + "</p><p>Vence en 5 minutos y solo puede usarse una vez. Si no solicitaste este código, ignora este mensaje.</p>";
                cliente.EnableSsl = ssl; cliente.DeliveryMethod = SmtpDeliveryMethod.Network; cliente.Timeout = 15000;
                if (!String.IsNullOrWhiteSpace(usuario)) cliente.Credentials = new NetworkCredential(usuario, clave ?? String.Empty);
                else cliente.UseDefaultCredentials = true;
                cliente.Send(mensaje);
            }
        }

        public static void EnviarEnlace(string correo, string nombre, string url)
        {
            string host = ConfigurationManager.AppSettings["LigaSmtpHost"];
            string remitente = ConfigurationManager.AppSettings["LigaCorreoRemitente"];
            string usuario = ConfigurationManager.AppSettings["LigaSmtpUsuario"];
            string clave = ConfigurationManager.AppSettings["LigaSmtpContrasena"];
            int puerto;
            if (!EstaConfigurado || !Int32.TryParse(ConfigurationManager.AppSettings["LigaSmtpPuerto"], out puerto))
                throw new InvalidOperationException("Falta configurar el correo SMTP de recuperacion.");

            bool ssl = !String.Equals(ConfigurationManager.AppSettings["LigaSmtpSsl"], "false", StringComparison.OrdinalIgnoreCase);
            using (var mensaje = new MailMessage())
            using (var cliente = new SmtpClient(host, puerto))
            {
                mensaje.From = new MailAddress(remitente, "Liga Arnaldo Chacon Soto");
                mensaje.To.Add(new MailAddress(correo));
                mensaje.Subject = "Recuperacion de contrasena - Liga Arnaldo Chacon Soto";
                mensaje.IsBodyHtml = true;
                string saludo = String.IsNullOrWhiteSpace(nombre) ? "Hola" : "Hola " + HttpUtility.HtmlEncode(nombre);
                mensaje.Body = "<p>" + saludo + ",</p>" +
                    "<p>Recibimos una solicitud para restablecer la contrasena de tu cuenta.</p>" +
                    "<p><a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\">Crear una nueva contrasena</a></p>" +
                    "<p>Este enlace vence en 30 minutos y solo se puede usar una vez. Si no solicitaste este cambio, ignora este mensaje.</p>" +
                    "<p>Liga Arnaldo Chacon Soto</p>";
                cliente.EnableSsl = ssl;
                cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
                cliente.Timeout = 15000;
                if (!String.IsNullOrWhiteSpace(usuario))
                    cliente.Credentials = new NetworkCredential(usuario, clave ?? String.Empty);
                else
                    cliente.UseDefaultCredentials = true;
                cliente.Send(mensaje);
            }
        }
    }
}
