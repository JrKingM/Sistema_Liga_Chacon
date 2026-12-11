<%@ Page Title="Usuarios | Liga Arnaldo Chacon Soto" Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="AdministrarUsuarios.aspx.cs" Inherits="SistemaLigaChacon.Vistas.AdministrarUsuarios" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="noindex, nofollow" />
</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <h1 class="mb-1">Usuarios</h1>
            <p class="text-secondary mb-0">El superadministrador administra todas las cuentas. El administrador crea y mantiene representantes de equipo.</p>
        </div>
    </div>
    <section class="content">
        <div class="container-fluid">
            <asp:Label ID="lblMensaje" runat="server" CssClass="alert alert-info d-block" Visible="false" />
            <div class="card card-primary card-outline">
                <div class="card-header">
                    <h2 class="card-title">Crear cuenta</h2>
                </div>
                <div class="card-body">
                    <div class="row g-3 align-items-end">
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtNombre">Nombre</label>
                            <asp:TextBox ID="txtNombre" runat="server" MaxLength="120" CssClass="form-control" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtUsuario">Usuario</label>
                            <asp:TextBox ID="txtUsuario" runat="server" MaxLength="60" CssClass="form-control" autocomplete="off" data-no-autofill="true" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtCorreoCuenta">Correo (requerido para cuentas administrativas)</label>
                            <asp:TextBox ID="txtCorreoCuenta" runat="server" TextMode="Email" MaxLength="254" CssClass="form-control" autocomplete="email" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="form-label" for="txtContrasena">Contraseña (minimo 10 caracteres)</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control" autocomplete="off" data-no-autofill="true" />
                                <button type="button" class="btn btn-outline-secondary" id="btnVerContrasenaUsuario" aria-label="Mostrar contrasena"><i class="bi bi-eye"></i></button>
                            </div>
                        </div>
                        <div class="col-12 col-md-2">
                            <label class="form-label" for="ddlRol">Rol</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Administrador" Value="ADMINISTRADOR" />
                                <asp:ListItem Text="Representante" Value="REPRESENTANTE" />
                                <asp:ListItem Text="Usuario" Value="USUARIO" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-1">
                            <label class="form-label" for="ddlEquipoCuenta">Equipo</label>
                            <asp:DropDownList ID="ddlEquipoCuenta" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-12 col-md-1">
                            <asp:Button ID="btnCrear" runat="server" Text="Crear" CssClass="btn btn-primary" OnClick="btnCrear_Click" OnClientClick="return confirm('Crear la cuenta con el rol seleccionado?');" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="card">
                <div class="card-header">
                    <h2 class="card-title">Cuentas registradas</h2>
                </div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="UsuarioId,Activo" CssClass="table table-striped align-middle" GridLines="None" OnRowCommand="gvUsuarios_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="NombreMostrar" HeaderText="Nombre" />
                            <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                            <asp:TemplateField HeaderText="Correo de seguridad"><ItemTemplate><asp:TextBox ID="txtCorreoFila" runat="server" Text='<%# Bind("CorreoElectronico") %>' TextMode="Email" CssClass="form-control" MaxLength="254" /></ItemTemplate></asp:TemplateField>
                            <asp:BoundField DataField="Rol" HeaderText="Rol" />
                            <asp:BoundField DataField="NombreEquipo" HeaderText="Equipo" />
                            <asp:BoundField DataField="Activo" HeaderText="Activo" />
                            <asp:BoundField DataField="CreadoEn" HeaderText="Creado" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:ButtonField ButtonType="Button" CommandName="CambiarEstado" Text="Activar / desactivar" HeaderText="Acción" />
                            <asp:ButtonField ButtonType="Button" CommandName="Eliminar" Text="Eliminar" />
                            <asp:ButtonField ButtonType="Button" CommandName="GuardarCorreo" Text="Guardar correo" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="card card-secondary card-outline" runat="server" id="pnlBitacora">
                <div class="card-header"><h2 class="card-title"><i class="bi bi-shield-check me-2"></i>Actividad administrativa reciente</h2></div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvBitacora" runat="server" AutoGenerateColumns="false" CssClass="table table-striped align-middle" GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="CreadoEn" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="NombreMostrar" HeaderText="Usuario" />
                            <asp:BoundField DataField="Accion" HeaderText="Accion" />
                            <asp:BoundField DataField="Entidad" HeaderText="Tipo" />
                            <asp:BoundField DataField="EntidadId" HeaderText="ID" />
                            <asp:BoundField DataField="Detalle" HeaderText="Detalle" />
                        </Columns>
                        <EmptyDataTemplate><div class="text-secondary">Todavia no hay cambios registrados.</div></EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </section>
    <script>
        (function () {
            var button = document.getElementById('btnVerContrasenaUsuario');
            var password = document.getElementById('<%= txtContrasena.ClientID %>');
            if (!button || !password) return;
            button.addEventListener('click', function () {
                var mostrar = password.type === 'password';
                password.type = mostrar ? 'text' : 'password';
                button.setAttribute('aria-label', mostrar ? 'Ocultar contrasena' : 'Mostrar contrasena');
                button.innerHTML = mostrar ? '<i class="bi bi-eye-slash"></i>' : '<i class="bi bi-eye"></i>';
            });
        })();
    </script>
</asp:Content>
