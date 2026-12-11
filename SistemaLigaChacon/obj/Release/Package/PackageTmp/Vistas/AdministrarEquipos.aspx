<%@ Page Title="Administrar equipos | Liga Arnaldo Chacon Soto" Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="AdministrarEquipos.aspx.cs" Inherits="SistemaLigaChacon.Vistas.AdministrarEquipos" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="noindex, nofollow" />
    <style>
        .fila-equipo-editable { cursor: pointer; }
        .fila-equipo-editable:hover > td { background-color: #eef6ff !important; }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <div class="d-flex justify-content-between align-items-center flex-wrap gap-3">
                <div>
                    <h1 class="mb-1">Administrar equipos</h1>
                    <p class="text-secondary mb-0">Equipos inscritos en la competencia seleccionada.</p>
                </div>
                <button type="button" class="btn btn-primary" onclick="prepararNuevoEquipo()">
                    <i class="bi bi-plus-lg me-1"></i>Nuevo
                </button>
            </div>
        </div>
    </div>

    <section class="content">
        <div class="container-fluid">
            <asp:Label ID="lblMensaje" runat="server"
                CssClass="alert alert-info d-block" Visible="false" />

            <div class="modal fade" id="modalEquipo" tabindex="-1" aria-labelledby="tituloModalEquipo" aria-hidden="true">
                <div class="modal-dialog modal-xl modal-dialog-scrollable">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h2 class="modal-title fs-5" id="tituloModalEquipo">Nuevo equipo</h2>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                        </div>
                        <div class="modal-body">
                <asp:HiddenField ID="hfEquipoEditarId" runat="server" />
                <asp:HiddenField ID="hfCompetenciaEquipo" runat="server" />
                    <div class="row g-3 align-items-end">
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="ddlCategoria">
                                Categoria
                            </label>
                            <asp:DropDownList ID="ddlCategoria" runat="server"
                                CssClass="form-select" />
                            <div class="form-text">Elige Mayor o Intermedia. La asignacion se guarda en la competencia vigente.</div>
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtCodigo">Codigo corto</label>
                            <asp:TextBox ID="txtCodigo" runat="server"
                                CssClass="form-control" MaxLength="10" placeholder="Opcional: se genera del nombre" />
                            <div class="form-text">Dejalo vacio para generarlo automaticamente.</div>
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtNombre">Nombre del club</label>
                            <asp:TextBox ID="txtNombre" runat="server"
                                CssClass="form-control" MaxLength="120" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtRepresentante">
                                Representante
                            </label>
                            <asp:TextBox ID="txtRepresentante" runat="server"
                                CssClass="form-control" MaxLength="120" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtTelefono">Telefono</label>
                            <asp:TextBox ID="txtTelefono" runat="server"
                                CssClass="form-control" MaxLength="30" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="ddlEstadoNuevo">Estado</label>
                            <asp:DropDownList ID="ddlEstadoNuevo" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Activo" Value="ACTIVO" Selected="True" />
                                <asp:ListItem Text="Inactivo" Value="INACTIVO" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label" for="fuLogo">
                                O arrastra/selecciona una imagen del dispositivo
                            </label>
                            <div id="logoDropZone"
                                class="border border-2 border-secondary border-dashed rounded p-3 text-center">
                                <asp:FileUpload ID="fuLogo" runat="server"
                                    CssClass="form-control" accept=".jpg,.jpeg,.png,.gif,image/jpeg,image/png,image/gif" />
                                <div class="small text-secondary mt-2">
                                    JPG, PNG o GIF. Maximo 3 MB.
                                </div>
                                <img id="logoPreview" alt="Vista previa del escudo"
                                    class="img-thumbnail mt-2"
                                    style="max-height: 100px; display: none;" />
                            </div>
                        </div>
                        <div class="col-12">
                            <asp:Button ID="btnCrear" runat="server"
                                Text="Guardar equipo"
                                CssClass="btn btn-primary"
                                OnClick="btnCrear_Click" />
                        </div>
                    </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="panelEditarEquipo" class="card card-warning card-outline mb-3" style="display:none;">
                <div class="card-header">
                    <h2 class="card-title">Editar equipo seleccionado</h2>
                </div>
                <div class="card-body">
                    <div class="row g-3 align-items-end">
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtCodigoEditar">Codigo corto</label>
                            <asp:TextBox ID="txtCodigoEditar" runat="server" CssClass="form-control" MaxLength="10" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtNombreEditar">Nombre del club</label>
                            <asp:TextBox ID="txtNombreEditar" runat="server" CssClass="form-control" MaxLength="120" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtRepresentanteEditar">Representante</label>
                            <asp:TextBox ID="txtRepresentanteEditar" runat="server" CssClass="form-control" MaxLength="120" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtTelefonoEditar">Telefono</label>
                            <asp:TextBox ID="txtTelefonoEditar" runat="server" CssClass="form-control" MaxLength="30" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="txtCategoriaEditar">Categoria</label>
                            <asp:TextBox ID="txtCategoriaEditar" runat="server" CssClass="form-control" ReadOnly="true" />
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="ddlEstadoEditar">Estado</label>
                            <asp:DropDownList ID="ddlEstadoEditar" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Activo" Value="ACTIVO" />
                                <asp:ListItem Text="Inactivo" Value="INACTIVO" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label" for="fuLogoEditar">Cambiar escudo (opcional)</label>
                            <asp:FileUpload ID="fuLogoEditar" runat="server" CssClass="form-control"
                                accept=".jpg,.jpeg,.png,.gif,image/jpeg,image/png,image/gif" />
                        </div>
                        <div class="col-12 d-flex gap-2">
                            <asp:Button ID="btnGuardarEdicion" runat="server" Text="Guardar cambios"
                                CssClass="btn btn-success" OnClick="btnGuardarEdicion_Click" />
                            <button type="button" class="btn btn-danger" onclick="cancelarEdicionEquipo()">Cancelar</button>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <h2 class="card-title">Equipos inscritos</h2>
                    <div class="card-tools">
                        <label class="visually-hidden" for="ddlFiltroCategoria">Filtrar por categoria</label>
                        <asp:DropDownList ID="ddlFiltroCategoria" runat="server" CssClass="form-select form-select-sm"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlFiltroCategoria_SelectedIndexChanged" />
                    </div>
                </div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvEquipos" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-striped align-middle"
                        GridLines="None" DataKeyNames="EquipoId"
                        OnRowDataBound="gvEquipos_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Codigo" ReadOnly="true" />
                            <asp:BoundField DataField="Nombre" HeaderText="Equipo" ReadOnly="true" />
                            <asp:TemplateField HeaderText="Representante">
                                <ItemTemplate><%#: Eval("Representante") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Telefono">
                                <ItemTemplate><%#: Eval("Telefono") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Categoria" HeaderText="Categoria" ReadOnly="true" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate><%#: Eval("Estado") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <button type="button" class="btn btn-sm btn-primary" onclick="abrirEdicionEquipo(this); event.stopPropagation();">Editar</button>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="alert alert-light border mb-0">
                                No hay equipos inscritos en esta competencia.
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <div class="card card-outline card-secondary">
                <div class="card-header">
                    <h2 class="card-title">Plantilla del equipo</h2>
                </div>
                <div class="card-body">
                    <p class="text-secondary">
                        Registra jugadores para poder asociarles tarjetas y otras estadisticas.
                    </p>
                    <div class="row g-3 align-items-end">
                        <div class="col-12 col-md-4">
                            <label class="form-label" for="ddlEquipoPlantilla">Equipo</label>
                            <asp:DropDownList ID="ddlEquipoPlantilla" runat="server"
                                CssClass="form-select" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlEquipoPlantilla_SelectedIndexChanged" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtNombresJugador">Nombres</label>
                            <asp:TextBox ID="txtNombresJugador" runat="server"
                                CssClass="form-control" MaxLength="80" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtApellidosJugador">Apellidos</label>
                            <asp:TextBox ID="txtApellidosJugador" runat="server"
                                CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-12 col-md-1">
                            <label class="form-label" for="txtDorsal">Dorsal</label>
                            <asp:TextBox ID="txtDorsal" runat="server"
                                CssClass="form-control" TextMode="Number"
                                min="1" max="99" />
                        </div>
                        <div class="col-12 col-md-1">
                            <asp:Button ID="btnAgregarJugador" runat="server"
                                Text="Agregar" CssClass="btn btn-secondary"
                                OnClick="btnAgregarJugador_Click" />
                        </div>
                    </div>
                    <div class="table-responsive mt-3">
                        <asp:GridView ID="gvPlantilla" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-sm table-striped align-middle"
                            GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="Dorsal" HeaderText="Dorsal" />
                                <asp:BoundField DataField="Nombres" HeaderText="Nombres" />
                                <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="alert alert-light border mb-0">
                                    Este equipo aun no tiene jugadores registrados.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <script>
        function prepararNuevoEquipo() {
            document.getElementById('panelEditarEquipo').style.display = 'none';
            document.getElementById('<%= hfEquipoEditarId.ClientID %>').value = '';
            document.getElementById('<%= hfCompetenciaEquipo.ClientID %>').value = '';
            document.getElementById('<%= txtCodigo.ClientID %>').value = '';
            document.getElementById('<%= txtNombre.ClientID %>').value = '';
            document.getElementById('<%= txtRepresentante.ClientID %>').value = '';
            document.getElementById('<%= txtTelefono.ClientID %>').value = '';
            document.getElementById('<%= fuLogo.ClientID %>').value = '';
            document.getElementById('<%= ddlCategoria.ClientID %>').value =
                document.getElementById('<%= ddlFiltroCategoria.ClientID %>').value;
            document.getElementById('<%= ddlCategoria.ClientID %>').disabled = false;
            document.getElementById('<%= ddlEstadoNuevo.ClientID %>').disabled = false;
            document.getElementById('<%= ddlEstadoNuevo.ClientID %>').value = 'ACTIVO';
            document.getElementById('<%= btnCrear.ClientID %>').value = 'Guardar equipo';
            document.getElementById('tituloModalEquipo').textContent = 'Nuevo equipo';
            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEquipo')).show();
        }

        function abrirEdicionEquipo(boton) {
            var fila = boton.closest('tr');
            document.getElementById('<%= hfEquipoEditarId.ClientID %>').value = fila.dataset.equipoId;
            document.getElementById('<%= hfCompetenciaEquipo.ClientID %>').value = fila.dataset.competenciaId;
            document.getElementById('<%= txtCodigoEditar.ClientID %>').value = fila.dataset.codigo || '';
            document.getElementById('<%= txtNombreEditar.ClientID %>').value = fila.dataset.nombre || '';
            document.getElementById('<%= txtRepresentanteEditar.ClientID %>').value = fila.dataset.representante || '';
            document.getElementById('<%= txtTelefonoEditar.ClientID %>').value = fila.dataset.telefono || '';
            document.getElementById('<%= txtCategoriaEditar.ClientID %>').value = fila.dataset.categoria || '';
            document.getElementById('<%= ddlEstadoEditar.ClientID %>').value = fila.dataset.estado;
            document.getElementById('<%= fuLogoEditar.ClientID %>').value = '';
            var panel = document.getElementById('panelEditarEquipo');
            panel.style.display = 'block';
            panel.scrollIntoView({ behavior: 'smooth', block: 'start' });
            document.getElementById('<%= txtRepresentanteEditar.ClientID %>').focus();
        }

        function cancelarEdicionEquipo() {
            document.getElementById('panelEditarEquipo').style.display = 'none';
            document.getElementById('<%= hfEquipoEditarId.ClientID %>').value = '';
            document.getElementById('<%= hfCompetenciaEquipo.ClientID %>').value = '';
        }

        (function () {
            var input = document.getElementById('<%= fuLogo.ClientID %>');
            var zone = document.getElementById('logoDropZone');
            var preview = document.getElementById('logoPreview');

            function showImage(source) {
                preview.src = source;
                preview.style.display = 'inline-block';
            }

            function showSelectedFile() {
                if (input.files && input.files.length) {
                    showImage(URL.createObjectURL(input.files[0]));
                }
            }

            zone.addEventListener('dragover', function (event) {
                event.preventDefault();
                zone.classList.add('border-primary');
            });
            zone.addEventListener('dragleave', function () {
                zone.classList.remove('border-primary');
            });
            zone.addEventListener('drop', function (event) {
                event.preventDefault();
                zone.classList.remove('border-primary');
                if (event.dataTransfer.files.length) {
                    input.files = event.dataTransfer.files;
                    showSelectedFile();
                }
            });
            document.addEventListener('click', function (event) {
                var fila = event.target.closest('tr[data-equipo-id]');
                if (fila && !event.target.closest('button,a,input,select,label')) {
                    var boton = fila.querySelector('button');
                    if (boton) abrirEdicionEquipo(boton);
                }
            });
        })();
    </script>
</asp:Content>
