using System;

namespace SistemaLigaChacon.Vistas
{
    public partial class Ayuda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            bool sesionActiva = SistemaLigaChacon.Logica.SeguridadWeb.RefrescarSesion(this);
            bool administrador = sesionActiva && SistemaLigaChacon.Logica.SeguridadWeb.EsAdministrador(Session);
            bool representante = sesionActiva && SistemaLigaChacon.Logica.SeguridadWeb.EsRepresentante(Session);
            pnlResumenAdministrador.Visible = administrador;
            pnlResumenRepresentante.Visible = representante;
            pnlGuiasAdministrador.Visible = administrador;
            pnlGuiasGestionEquipo.Visible = administrador || representante;
            pnlGuiasSanciones.Visible = administrador;
            pnlManualAdministrador.Visible = administrador;
        }
    }
}
