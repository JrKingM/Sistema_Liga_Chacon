<%@ Page Title="Mi perfil | Liga Arnaldo Chacon Soto" MetaDescription="Consulta y actualiza los datos de tu perfil." Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Perfil" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="noindex, nofollow" />
    <style>
        .perfil-avatar { width: 112px; height: 112px; border-radius: 50%; object-fit: cover; }
        .perfil-iniciales { width: 112px; height: 112px; border-radius: 50%; display: flex; align-items: center; justify-content: center; color: #fff; font-size: 2rem; font-weight: 700; letter-spacing: .04em; }
        .perfil-avatar-contenedor { position: relative; flex: 0 0 112px; width: 112px; height: 112px; }
        .perfil-camara { position: absolute; right: 0; bottom: 0; display: grid; width: 38px; height: 38px; place-items: center; color: #fff; background: #0b563f; border: 3px solid #d6ad4f; border-radius: 50%; cursor: pointer; box-shadow: 0 2px 6px #0003; }
        .perfil-camara:hover { color: #fff; background: #083e2e; }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <h1 class="mb-1">Mi perfil</h1>
            <p class="text-secondary mb-0">Consulta los datos guardados en tu cuenta y agrega una foto si deseas.</p>
        </div>
    </div>
    <section class="content">
        <div class="container-fluid">
            <asp:Label ID="lblMensaje" runat="server" CssClass="alert alert-info d-block" Visible="false" />
            <div class="row g-3">
                <div class="col-12 col-xl-7">
                    <div class="card card-primary card-outline h-100">
                        <div class="card-header"><h2 class="card-title">Datos de la cuenta</h2></div>
                        <div class="card-body">
                            <div class="d-flex align-items-center gap-3 mb-4">
                                <div class="perfil-avatar-contenedor">
                                    <asp:Image ID="imgPerfil" runat="server" CssClass="perfil-avatar" AlternateText="Foto de perfil" Visible="false" />
                                    <asp:Panel ID="pnlIniciales" runat="server" CssClass="perfil-iniciales">
                                        <asp:Label ID="lblIniciales" runat="server" />
                                    </asp:Panel>
                                    <label class="perfil-camara" for="<%=fuFotoPerfil.ClientID %>" title="Elegir o tomar una foto" aria-label="Elegir o tomar una foto de perfil">
                                        <i class="bi bi-camera-fill"></i>
                                    </label>
                                </div>
                                <div>
                                    <h3 class="h5 mb-1"><asp:Literal ID="litNombreMostrar" runat="server" /></h3>
                                    <span class="text-secondary"><asp:Literal ID="litRol" runat="server" /></span>
                                </div>
                            </div>
                            <dl class="row mb-0">
                                <dt class="col-sm-4">Usuario</dt><dd class="col-sm-8"><asp:Literal ID="litUsuario" runat="server" /></dd>
                                <dt class="col-sm-4">Correo electronico</dt><dd class="col-sm-8"><asp:Literal ID="litCorreo" runat="server" /></dd>
                                <dt class="col-sm-4">Estado</dt><dd class="col-sm-8"><asp:Literal ID="litEstado" runat="server" /></dd>
                                <dt class="col-sm-4">Cuenta creada</dt><dd class="col-sm-8"><asp:Literal ID="litCreado" runat="server" /></dd>
                            </dl>
                            <div class="form-text mt-3">La contraseña no se muestra ni se puede recuperar desde esta vista.</div>
                        </div>
                    </div>
                </div>
                <asp:FileUpload ID="fuFotoPerfil" runat="server" CssClass="visually-hidden"
                    accept=".jpg,.jpeg,.png,.gif,image/jpeg,image/png,image/gif" />
                <asp:Button ID="btnGuardarFoto" runat="server" Text="Guardar foto"
                    CssClass="d-none" OnClick="btnGuardarFoto_Click" UseSubmitBehavior="true" />
                <div class="col-12" id="cambiar-contrasena">
                    <div class="card card-secondary card-outline">
                        <div class="card-header"><h2 class="card-title"><i class="bi bi-shield-lock me-2"></i>Cambiar contraseña</h2></div>
                        <div class="card-body">
                            <p class="text-secondary">Confirma tu contraseña actual y escribe una nueva de al menos 10 caracteres.</p>
                            <div class="row g-3">
                                <div class="col-12 col-md-4">
                                    <asp:Label ID="lblActual" runat="server" AssociatedControlID="txtActual" CssClass="form-label" Text="Contraseña actual" />
                                    <asp:TextBox ID="txtActual" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control" autocomplete="current-password" />
                                </div>
                                <div class="col-12 col-md-4">
                                    <asp:Label ID="lblNueva" runat="server" AssociatedControlID="txtNueva" CssClass="form-label" Text="Nueva contraseña" />
                                    <asp:TextBox ID="txtNueva" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control" autocomplete="new-password" />
                                </div>
                                <div class="col-12 col-md-4">
                                    <asp:Label ID="lblConfirmar" runat="server" AssociatedControlID="txtConfirmar" CssClass="form-label" Text="Confirmar nueva contraseña" />
                                    <asp:TextBox ID="txtConfirmar" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control" autocomplete="new-password" />
                                </div>
                                <div class="col-12">
                                    <asp:Button ID="btnGuardar" runat="server" Text="Actualizar contraseña" CssClass="btn btn-secondary" OnClick="btnGuardar_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
