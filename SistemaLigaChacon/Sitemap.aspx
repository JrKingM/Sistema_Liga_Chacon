<%@ Page Language="C#" ContentType="application/xml; charset=utf-8" %><%
    if (!Request.IsSecureConnection)
    {
        var httpsUrl = new UriBuilder(Request.Url) { Scheme = Uri.UriSchemeHttps, Port = -1 };
        Response.RedirectPermanent(httpsUrl.Uri.AbsoluteUri, true);
    }
    var baseUrl = "https://" + Request.Url.Authority + ResolveUrl("~/");
    var pages = new[] { "Vistas/Home.aspx", "Vistas/Equipos.aspx", "Vistas/Posiciones.aspx", "Vistas/PartidosResultados.aspx", "Vistas/Campeones.aspx", "Vistas/Ayuda.aspx" };
    Response.Write("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
    Response.Write("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
    foreach (var page in pages)
    {
        var url = baseUrl.TrimEnd('/') + "/" + page;
        Response.Write("<url><loc>" + Server.HtmlEncode(url) + "</loc></url>");
    }
    Response.Write("</urlset>");
%>
