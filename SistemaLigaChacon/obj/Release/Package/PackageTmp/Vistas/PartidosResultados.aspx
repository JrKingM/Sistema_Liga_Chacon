<%@ Page Title="Partidos y resultados | Liga Arnaldo Chacon Soto" MetaDescription="Consulta el calendario completo, proximos partidos y marcadores de la Liga Arnaldo Chacon Soto." Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="PartidosResultados.aspx.cs" Inherits="SistemaLigaChacon.Vistas.PartidosResultados" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="index, follow" />
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <div class="row align-items-center">
                <div class="col-sm-8">
                    <h1 class="mb-1">Partidos y resultados</h1>
                    <p class="text-secondary mb-0">Calendario y marcadores del torneo por categoria.</p>
                </div>
                <div class="col-sm-4">
                    <div class="btn-group float-sm-end" role="group" aria-label="Filtrar categoria">
                        <asp:HyperLink ID="lnkMayor" runat="server" CssClass="btn btn-success" Text="Liga Mayor" />
                        <asp:HyperLink ID="lnkIntermedia" runat="server" CssClass="btn btn-outline-success" Text="Liga Intermedia" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <section class="content">
        <div class="container-fluid">
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false" />
            <div class="row g-3">
                <div class="col-12 col-xl-6">
                    <div class="card card-primary card-outline h-100">
                        <div class="card-header"><h2 class="card-title">Calendario y proximos partidos</h2></div>
                        <div class="card-body">
                            <asp:Repeater ID="rptProximos" runat="server">
                                <ItemTemplate>
                                    <article class="border-bottom py-3">
                                        <div class="d-flex justify-content-between flex-wrap gap-2 small text-secondary">
                                            <span>Jornada <%#: Eval("Jornada") %></span>
                                            <time><%#: Eval("FechaHora", "{0:dddd dd/MM/yyyy, HH:mm}") %></time>
                                        </div>
                                        <div class="fs-5 fw-semibold my-1"><%#: Eval("EquipoLocal") %> <span class="text-secondary">vs</span> <%#: Eval("EquipoVisita") %></div>
                                        <div class="small text-secondary"><i class="bi bi-geo-alt"></i> <%#: Eval("Cancha") %></div>
                                    </article>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlProximosVacio" runat="server" CssClass="text-secondary py-3" Visible="false">
                                No hay partidos pendientes registrados para esta categoria.
                            </asp:Panel>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-xl-6">
                    <div class="card card-success card-outline h-100">
                        <div class="card-header"><h2 class="card-title">Resultados disputados</h2></div>
                        <div class="card-body">
                            <asp:Repeater ID="rptResultados" runat="server">
                                <ItemTemplate>
                                    <section class="resultados-jornada mb-3">
                                        <h3 class="h6 fw-bold bg-light border rounded px-3 py-2 mb-0">
                                            Jornada <%#: Eval("Jornada") %>
                                            <span class="badge text-bg-secondary float-end"><%#: Eval("Cantidad") %> partidos</span>
                                        </h3>
                                        <asp:Repeater ID="rptPartidosJornada" runat="server" DataSource='<%# Eval("Partidos") %>'>
                                            <ItemTemplate>
                                                <article class="border-bottom py-3 px-2">
                                                    <div class="d-flex justify-content-end small text-secondary mb-1">
                                                        <time><%#: Eval("FechaHora", "{0:dd/MM/yyyy}") %></time>
                                                    </div>
                                                    <div class="d-flex align-items-center justify-content-between gap-2 my-1">
                                                        <span class="fw-semibold"><%#: Eval("EquipoLocal") %></span>
                                                        <strong class="fs-4 text-success text-nowrap"><%#: Eval("GolesLocal") %> - <%#: Eval("GolesVisita") %></strong>
                                                        <span class="fw-semibold text-end"><%#: Eval("EquipoVisita") %></span>
                                                    </div>
                                                </article>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </section>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlResultadosVacio" runat="server" CssClass="text-secondary py-3" Visible="false">
                                No hay resultados registrados para esta categoria.
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
