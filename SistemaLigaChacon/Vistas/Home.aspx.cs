using System;
using System.IO;

namespace SistemaLigaChacon.Vistas
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            const string rutaWeb = "~/Images/estadio.jpg";
            if (File.Exists(Server.MapPath(rutaWeb)))
            {
                imgEstadio.ImageUrl = ResolveUrl(rutaWeb);
                imgEstadio.Visible = true;
            }
        }
    }
}
