<%@ Page Title="Liga Arnaldo Chacon Soto | Historia e informacion" MetaDescription="Conoce la historia, sede y proposito de la Liga de Futbol Arnaldo Chacon Soto de Santa Cruz de Yojoa, Honduras." Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Home" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta property="og:type" content="website" />
    <meta property="og:locale" content="es_HN" />
    <meta property="og:site_name" content="Liga Arnaldo Chacón Soto" />
    <meta property="og:title" content="Liga de Fútbol Arnaldo Chacón Soto | Santa Cruz de Yojoa" />
    <meta property="og:description" content="Historia, equipos, posiciones, resultados y campeones de la Liga de Fútbol Arnaldo Chacón Soto en Santa Cruz de Yojoa, Honduras." />
    <meta property="og:image" content="<%= Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logo Liga.jpeg") %>" />
    <meta name="twitter:card" content="summary" />
    <meta name="twitter:title" content="Liga de Fútbol Arnaldo Chacón Soto" />
    <meta name="twitter:description" content="Equipos, posiciones, resultados e historia del fútbol en Santa Cruz de Yojoa, Honduras." />
    <script type="application/ld+json">
    {"@context":"https://schema.org","@type":"SportsOrganization","name":"Liga de Futbol Arnaldo Chacon Soto","url":"<%= Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/") %>","foundingDate":"1985-01-20","sport":"Soccer","logo":"<%= Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logo Liga.jpeg") %>","address":{"@type":"PostalAddress","addressLocality":"Santa Cruz de Yojoa","addressRegion":"Cortes","addressCountry":"HN"}}
    </script>
    <style>
        .liga-portada { background: linear-gradient(135deg, #087443, #064b36); color: #fff; border-radius: .5rem; }
        .liga-logo { width: min(100%, 240px); max-height: 240px; object-fit: contain; background: #fff; border-radius: 1rem; padding: .75rem; }
        .dato-liga { height: 100%; }
        .app-main .estadio-foto { display:block; width:100%; height:clamp(240px, 38vw, 430px); object-fit:cover; border-radius:.5rem; }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <h1 class="mb-1">Liga de Futbol Arnaldo Chacon Soto</h1>
            <p class="text-secondary mb-0">Santa Cruz de Yojoa, Cortes, Honduras C.A.</p>
        </div>
    </div>

    <section class="content" aria-labelledby="titulo-liga">
        <div class="container-fluid">
            <div class="liga-portada p-4 p-lg-5 mb-4">
                <div class="row align-items-center g-4">
                    <div class="col-12 col-lg-4 text-center">
                        <img class="liga-logo" src="<%= ResolveUrl("~/Images/Logo Liga.jpeg") %>" alt="Escudo oficial de la Liga Arnaldo Chacon Soto" />
                    </div>
                    <div class="col-12 col-lg-8">
                        <div class="text-uppercase small fw-semibold opacity-75">Santa Cruz de Yojoa, Cortes</div>
                        <h2 id="titulo-liga" class="display-6 fw-bold mt-2">Futbol que une a nuestra comunidad</h2>
                        <p class="lead mb-0">Una liga local con historia, identidad y espacio para que los clubes y sus futbolistas compitan y representen a sus comunidades.</p>
                    </div>
                </div>
            </div>

            <div class="row g-3 mb-4">
                <div class="col-12 col-md-6 col-xl-3"><div class="card card-success card-outline dato-liga"><div class="card-body"><div class="text-secondary small">Fundacion</div><div class="fs-5 fw-semibold">20 de enero de 1985</div></div></div></div>
                <div class="col-12 col-md-6 col-xl-3"><div class="card card-primary card-outline dato-liga"><div class="card-body"><div class="text-secondary small">Lugar</div><div class="fs-5 fw-semibold">Santa Cruz de Yojoa</div></div></div></div>
                <div class="col-12 col-md-6 col-xl-3"><div class="card card-warning card-outline dato-liga"><div class="card-body"><div class="text-secondary small">Categorias</div><div class="fs-5 fw-semibold">Mayor e Intermedia</div></div></div></div>
                <div class="col-12 col-md-6 col-xl-3"><div class="card card-danger card-outline dato-liga"><div class="card-body"><div class="text-secondary small">Torneo actual</div><div class="fs-5 fw-semibold">2026 - 2027</div><div class="small text-secondary">Lic. Marlon Javier Pineda</div></div></div></div>
            </div>

            <div class="card card-success card-outline">
                <div class="card-header"><h2 class="card-title">Estadio Municipal Álex Pineda Chacón</h2></div>
                <div class="card-body">
                    <asp:Image ID="imgEstadio" runat="server" CssClass="estadio-foto mb-3" AlternateText="Estadio Municipal Álex Pineda Chacón" Visible="false" />
                    <div class="row g-3"><div class="col-md-6"><span class="text-secondary">Ubicación</span><div class="fw-semibold">Santa Cruz de Yojoa, Cortés, Honduras</div></div><div class="col-md-6"><span class="text-secondary">Capacidad</span><div class="fw-semibold">3,000 espectadores</div></div></div>
                </div>
            </div>
            <div class="card card-success card-outline">
                <div class="card-header"><h2 class="card-title">Nuestra historia</h2></div>
                <div class="card-body">
                    <p>La Liga de Futbol Arnaldo Chacon Soto fue fundada el 20 de enero de 1985 en Santa Cruz de Yojoa, Cortes. Desde entonces, la liga brinda a los clubes de la zona un espacio organizado para reunirse alrededor del futbol y competir representando a sus comunidades.</p>
                    <p class="mb-0">Con el paso del tiempo, la liga ha mantenido vivo ese proposito: promover la participacion deportiva, el trabajo en equipo y la convivencia entre jugadores, directivos y aficionados. Sus categorias Mayor e Intermedia permiten que mas equipos formen parte de esta tradicion local y que cada temporada escriba un nuevo capitulo de su historia.</p>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
