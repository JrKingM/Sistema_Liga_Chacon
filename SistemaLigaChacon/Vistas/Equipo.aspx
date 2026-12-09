<%@ Page Title="Ficha del equipo | Liga Arnaldo Chacon Soto" MetaDescription="Informacion publica de los clubes participantes de la Liga Arnaldo Chacon Soto." Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="Equipo.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Equipo" %>
<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="index, follow" />
    <style>
        .team-profile-crest { width: 180px; height: 180px; object-fit: contain; }
        .team-rating-stars label { margin-right: .55rem; color: #c28a16; font-size: 1.15rem; cursor: pointer; }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <ol class="breadcrumb mb-2"><li class="breadcrumb-item"><a href="Home.aspx">Inicio</a></li><li class="breadcrumb-item"><a href="Equipos.aspx">Equipos</a></li><li class="breadcrumb-item active">Ficha del equipo</li></ol>
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />
            <asp:Panel ID="pnlFicha" runat="server" Visible="false">
                <div class="card card-success card-outline">
                    <div class="card-body p-4">
                        <div class="row align-items-center g-4">
                            <div class="col-12 col-md-3 text-center"><asp:Image ID="imgEscudo" runat="server" CssClass="team-profile-crest" AlternateText="Escudo del club" /></div>
                            <div class="col-12 col-md-9">
                                <span class="badge text-bg-success mb-2"><asp:Literal ID="litCategoria" runat="server" /></span>
                                <h1 class="display-6 fw-bold"><asp:Literal ID="litNombre" runat="server" /></h1>
                                <p class="text-secondary mb-0">Club participante de la Liga Arnaldo Chacon Soto, Santa Cruz de Yojoa, Cortes.</p>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card card-outline card-warning mb-3">
                    <div class="card-body d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3">
                        <div>
                            <h2 class="h5 mb-1">Valoracion de los aficionados</h2>
                            <div><span class="text-warning"><i class="bi bi-star-fill"></i></span>
                                <strong><asp:Literal ID="litPromedioValoracion" runat="server" Text="0.0" /></strong>
                                <span class="text-secondary">/ 5 · <asp:Literal ID="litCantidadValoraciones" runat="server" Text="0" /> valoraciones</span>
                            </div>
                        </div>
                        <asp:Panel ID="pnlValorarEquipo" runat="server" Visible="false" CssClass="d-flex flex-wrap align-items-center gap-2">
                            <asp:RadioButtonList ID="rblValoracion" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="team-rating-stars">
                                <asp:ListItem Text="★ 1" Value="1" />
                                <asp:ListItem Text="★ 2" Value="2" />
                                <asp:ListItem Text="★ 3" Value="3" />
                                <asp:ListItem Text="★ 4" Value="4" />
                                <asp:ListItem Text="★ 5" Value="5" />
                            </asp:RadioButtonList>
                            <asp:Button ID="btnGuardarValoracion" runat="server" Text="Valorar" CssClass="btn btn-sm btn-success" OnClick="btnGuardarValoracion_Click" />
                        </asp:Panel>
                        <asp:Panel ID="pnlIniciarSesionValoracion" runat="server" Visible="false">
                            <span class="text-secondary me-2"><asp:Literal ID="litAccesoValoracion" runat="server" /></span>
                            <asp:HyperLink ID="lnkAccesoValoracion" runat="server" CssClass="btn btn-sm btn-outline-success" Text="Iniciar sesion" />
                        </asp:Panel>
                        <asp:Label ID="lblValoracionMensaje" runat="server" CssClass="small" Visible="false" />
                    </div>
                </div>
                <div class="card card-outline card-success mb-3">
                    <div class="card-header"><h2 class="card-title">Comentarios de los aficionados</h2></div>
                    <div class="card-body">
                        <asp:Panel ID="pnlComentarEquipo" runat="server" Visible="false" CssClass="mb-3">
                            <label class="form-label" for="txtComentarioEquipo">Comparte tu opinion</label>
                            <asp:TextBox ID="txtComentarioEquipo" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" CssClass="form-control" />
                            <div class="d-flex justify-content-between align-items-center gap-2 mt-2">
                                <small class="text-secondary">Maximo 500 caracteres.</small>
                                <asp:Button ID="btnGuardarComentario" runat="server" Text="Publicar comentario" CssClass="btn btn-success" OnClick="btnGuardarComentario_Click" />
                            </div>
                            <asp:Label ID="lblComentarioMensaje" runat="server" CssClass="small d-block mt-2" Visible="false" />
                        </asp:Panel>
                        <asp:Panel ID="pnlComentariosVacios" runat="server" CssClass="text-secondary" Visible="false">Todavia no hay comentarios para este equipo.</asp:Panel>
                        <asp:Repeater ID="rptComentarios" runat="server">
                            <HeaderTemplate><div class="d-flex flex-column gap-3"></HeaderTemplate>
                            <ItemTemplate>
                                <article class="border rounded-3 p-3">
                                    <div class="d-flex flex-wrap justify-content-between gap-2 mb-1">
                                        <strong><%#: Eval("NombreMostrar") %></strong>
                                        <time class="small text-secondary"><%#: Eval("CreadoEn", "{0:dd/MM/yyyy HH:mm}") %></time>
                                    </div>
                                    <p class="mb-0" style="white-space: pre-line"><%#: Eval("Comentario") %></p>
                                </article>
                            </ItemTemplate>
                            <FooterTemplate></div></FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="row g-3">
                    <div class="col-12 col-lg-6"><div class="card h-100"><div class="card-header"><h2 class="card-title">Datos del club</h2></div><div class="card-body">
                        <dl class="row mb-0">
                            <asp:Panel ID="rowFundacion" runat="server" CssClass="row"><dt class="col-sm-5">Fundacion</dt><dd class="col-sm-7"><asp:Literal ID="litFundacion" runat="server" /></dd></asp:Panel>
                            <asp:Panel ID="rowColores" runat="server" CssClass="row"><dt class="col-sm-5">Colores del uniforme</dt><dd class="col-sm-7"><asp:Literal ID="litColores" runat="server" /></dd></asp:Panel>
                            <asp:Panel ID="rowDelegado" runat="server" CssClass="row"><dt class="col-sm-5">Delegado propietario</dt><dd class="col-sm-7"><asp:Literal ID="litDelegado" runat="server" /></dd></asp:Panel>
                            <asp:Panel ID="rowSuplente" runat="server" CssClass="row"><dt class="col-sm-5">Delegado suplente</dt><dd class="col-sm-7"><asp:Literal ID="litSuplente" runat="server" /></dd></asp:Panel>
                            <asp:Panel ID="rowPresidente" runat="server" CssClass="row"><dt class="col-sm-5">Presidente</dt><dd class="col-sm-7"><asp:Literal ID="litPresidente" runat="server" /></dd></asp:Panel>
                            <asp:Panel ID="rowTecnico" runat="server" CssClass="row"><dt class="col-sm-5">Director tecnico</dt><dd class="col-sm-7"><asp:Literal ID="litTecnico" runat="server" /></dd></asp:Panel>
                        </dl>
                        <asp:Panel ID="pnlDatosPendientes" runat="server" CssClass="text-secondary" Visible="false">La ficha publica de este club esta pendiente de completar.</asp:Panel>
                    </div></div></div>
                    <div class="col-12 col-lg-6"><div class="card h-100"><div class="card-header"><h2 class="card-title">Liga Arnaldo Chacon Soto</h2></div><div class="card-body"><p>Fundada el 20 de enero de 1985 en Santa Cruz de Yojoa, Cortes.</p><p>Torneo 2026-2027: Licenciado Marlon Javier Pineda.</p><p class="mb-0">Competencias en categorias Mayor e Intermedia.</p></div></div></div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlNoEncontrado" runat="server" CssClass="card" Visible="false"><div class="card-body"><h1 class="h4">No encontramos este equipo</h1><p class="mb-0">El club puede estar inactivo o el enlace no es valido.</p></div></asp:Panel>
            <a class="btn btn-outline-secondary mt-3" href="Equipos.aspx"><i class="bi bi-arrow-left"></i> Volver a equipos</a>
        </div>
    </div>
</asp:Content>
