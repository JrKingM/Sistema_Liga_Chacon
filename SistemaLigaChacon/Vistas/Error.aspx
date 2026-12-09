<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Error" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Error | Liga Arnaldo Chacon Soto</title>
    <style>
        :root { color-scheme: light; font-family: "Segoe UI", Arial, sans-serif; color: #18352b; background: #f2f6f4; }
        * { box-sizing: border-box; }
        body { min-height: 100vh; margin: 0; display: grid; place-items: center; padding: 1.25rem; background: radial-gradient(circle at 50% 0, #dff4e9, transparent 36rem), #f2f6f4; }
        main { width: min(100%, 34rem); padding: clamp(1.5rem, 6vw, 3rem); border: 1px solid #dce8e1; border-radius: 1.25rem; background: #fff; text-align: center; box-shadow: 0 1.25rem 3.5rem #18352b12; }
        .escudo { width: 4rem; height: 4rem; object-fit: contain; margin-bottom: 1rem; }
        .codigo { margin: 0; color: #16815c; font-size: clamp(4rem, 18vw, 6.5rem); font-weight: 800; letter-spacing: -.07em; line-height: 1; }
        h1 { margin: 1rem 0 .5rem; font-size: clamp(1.4rem, 5vw, 1.8rem); }
        p { margin: 0 auto; max-width: 36ch; color: #5b6b63; line-height: 1.65; }
        .acciones { display: flex; flex-wrap: wrap; justify-content: center; gap: .7rem; margin-top: 1.75rem; }
        a { display: inline-flex; justify-content: center; align-items: center; min-height: 2.75rem; padding: .65rem 1rem; border: 1px solid #16815c; border-radius: .55rem; color: #126b4d; font-weight: 700; text-decoration: none; }
        a:first-child { color: #fff; background: #16815c; }
        a:hover { filter: brightness(.94); }
        a:focus-visible { outline: 3px solid #f2b84b; outline-offset: 3px; }
    </style>
</head>
<body>
    <main>
        <img class="escudo" src="<%= ResolveUrl("~/Images/Logo Liga.jpeg") %>" alt="Escudo de la liga" />
        <p class="codigo"><asp:Literal ID="litCodigo" runat="server" /></p>
        <h1><asp:Literal ID="litTitulo" runat="server" /></h1>
        <p><asp:Literal ID="litDetalle" runat="server" /></p>
        <nav class="acciones" aria-label="Acciones">
            <a href="<%= ResolveUrl("~/Vistas/Home.aspx") %>">Ir al inicio</a>
            <a href="javascript:history.back()">Volver a la pagina anterior</a>
        </nav>
    </main>
</body>
</html>
