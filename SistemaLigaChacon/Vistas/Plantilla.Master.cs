using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaLigaChacon.Vistas
{
    public partial class Plantilla : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Request.IsSecureConnection) return;

            var httpsUrl = new UriBuilder(Request.Url)
            {
                Scheme = Uri.UriSchemeHttps,
                Port = -1
            };
            Response.RedirectPermanent(httpsUrl.Uri.AbsoluteUri, true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.Equals(
                VirtualPathUtility.GetFileName(Request.Path),
                "Acceso.aspx",
                StringComparison.OrdinalIgnoreCase))
            {
                bodyRoot.Attributes["class"] += " access-page";
            }

            bool haySesion = Session["UsuarioId"] != null;
            lnkAcceso.Visible = !haySesion;
            lnkAcceso.NavigateUrl = ResolveUrl("~/Vistas/Acceso.aspx");
            phMenuCuenta.Visible = haySesion;
            if (haySesion)
            {
                litUsuarioActual.Text = Server.HtmlEncode(
                    Convert.ToString(Session["NombreMostrar"]));
            }
            bool super = SistemaLigaChacon.Logica.SeguridadWeb.EsSuperadministrador(Session);
            bool administrador = SistemaLigaChacon.Logica.SeguridadWeb.EsAdministrador(Session);
            bool representante = SistemaLigaChacon.Logica.SeguridadWeb.EsRepresentante(Session);
            phAdminMenu.Visible = super || administrador || representante;
            phAdminUsuarios.Visible = super || administrador;
            phAdminEquipos.Visible = super || administrador || representante;
            phAdminTorneo.Visible = super || administrador;
            phAdminSanciones.Visible = super || administrador;
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/Vistas/Home.aspx"), true);
        }
    }
}
