<%@ Page Title="Acceso | Liga Arnaldo Chacon Soto" MetaDescription="Acceso de usuarios y administradores al portal de la Liga Arnaldo Chacon Soto." Language="C#" CodePage="65001" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="Acceso.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Acceso" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="robots" content="noindex, nofollow" />
    <style>
        body.access-page { background: #092f25 !important; }
        body.access-page .app-header,
        body.access-page .app-sidebar,
        body.access-page .app-footer { display: none !important; }
        body.access-page .app-wrapper { display: block !important; }
        body.access-page .app-main { margin-left: 0 !important; }
        body.access-page .app-content,
        body.access-page .app-main { background: transparent !important; }
        .access-wrap { position: relative; isolation: isolate; min-height: 100vh; display: grid; place-items: center; overflow: hidden; padding: 2rem 1rem; background: radial-gradient(ellipse at 50% 5%, #1b7051 0, #0e4b37 42%, #092f25 100%); }
        .access-wrap::before { position: absolute; z-index: -1; content: ""; inset: 8% 6%; border: 2px solid rgba(255,255,255,.12); border-radius: 1.5rem; }
        .access-wrap::after { position: absolute; z-index: -1; content: ""; width: min(45vw, 360px); aspect-ratio: 1; border: 2px solid rgba(255,255,255,.1); border-radius: 50%; box-shadow: 0 0 0 1px rgba(255,255,255,.04), 0 0 0 70px rgba(255,255,255,.025); }
        .access-card { width: min(100%, 480px); padding: clamp(1.5rem, 5vw, 2.6rem); background: rgba(255,255,255,.97); border: 1px solid rgba(255,255,255,.45); border-top: 5px solid #bd2730; border-radius: 1rem; box-shadow: 0 1.5rem 4rem rgba(0,0,0,.28); }
        .access-avatar { width: 124px; height: 124px; display: grid; place-items: center; margin: 0 auto 1.1rem; padding: .45rem; overflow: hidden; background: #fff; border: 3px solid #0b563f; border-radius: 1.2rem; box-shadow: 0 5px 18px rgba(9,47,37,.16); }
        .access-avatar img { display: block; width: 100%; height: 100%; object-fit: contain; }
        .access-title { color: #123d32; }
        .access-control { min-height: 50px; border: 2px solid #175b45; border-radius: .8rem !important; background: #fff; color: #172b24; }
        .access-control:focus { border-color: #bd2730; box-shadow: 0 0 0 .2rem rgba(189,39,48,.16); }
        .access-group .input-group-text { min-width: 48px; justify-content: center; border: 2px solid #175b45; border-right: 0; border-radius: .8rem 0 0 .8rem; background: #f3f7f4; color: #175b45; }
        .access-group .form-control { border-left: 0; border-radius: 0 .8rem .8rem 0 !important; }
        .access-group .btn { border: 2px solid #175b45; border-left: 0; border-radius: 0 .8rem .8rem 0; color: #175b45; }
        .access-primary { min-height: 50px; border: 0; border-radius: .8rem; background: #0b563f; font-size: 1.05rem; font-weight: 700; letter-spacing: .04em; box-shadow: 0 4px 0 #083e2e; }
        .access-primary:hover { background: #083e2e; }
        .access-link { color: #174d3a; font-weight: 600; }
        .access-note { color: #526960; font-size: .88rem; }
        @media (max-width: 575.98px) { .access-wrap::before { inset: 3% 2%; } .access-wrap::after { width: 70vw; } .access-avatar { width: 100px; height: 100px; } }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div id="accessLoginRoot" class="access-wrap">
        <main class="access-card">
            <div class="access-avatar"><img src="<%=ResolveUrl("~/Images/Logo Liga.jpeg") %>" alt="Escudo de la Liga Arnaldo Chacon Soto" /></div>
            <header class="text-center mb-4">
                <h1 class="h4 access-title fw-bold mb-1">Liga Arnaldo Chacon Soto</h1>
                <p class="access-note mb-0">Acceso seguro para usuarios y equipo administrativo</p>
            </header>

            <asp:Label ID="lblMensaje" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

            <asp:Panel ID="pnlConfiguracionInicial" runat="server" Visible="false">
                <h2 class="h5 access-title">Crear cuenta de superadministrador</h2>
                <p class="access-note">Usa el código de instalación de un solo uso para crear la cuenta principal.</p>
                <div class="mb-3"><label class="form-label" for="txtCodigoInicial">Código de instalación</label><input id="txtCodigoInicial" name="txtCodigoInicial" type="password" class="form-control access-control" autocomplete="off" required /></div>
                <div class="mb-3">
                    <label class="form-label" for="txtNombreMostrar">Nombre para mostrar</label>
                    <asp:TextBox ID="txtNombreMostrar" runat="server" MaxLength="120" CssClass="form-control access-control" autocomplete="name" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtNuevoUsuario">Usuario</label>
                        <asp:TextBox ID="txtNuevoUsuario" runat="server" MaxLength="60" CssClass="form-control access-control" autocomplete="off" data-no-autofill="true" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtCorreoInicial">Correo electronico</label>
                    <asp:TextBox ID="txtCorreoInicial" runat="server" TextMode="Email" MaxLength="254" CssClass="form-control access-control" autocomplete="email" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtNuevaContrasena">Contraseña (minimo 10 caracteres)</label>
                    <div class="input-group access-group">
                        <asp:TextBox ID="txtNuevaContrasena" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="off" data-no-autofill="true" />
                        <button type="button" class="btn" id="btnVerClaveInicial" aria-label="Mostrar contrasena"><i class="bi bi-eye"></i></button>
                    </div>
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtConfirmarNuevaContrasena">Confirmar contraseña</label>
                    <div class="input-group access-group">
                        <asp:TextBox ID="txtConfirmarNuevaContrasena" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="off" data-no-autofill="true" />
                        <button type="button" class="btn" id="btnVerClaveConfirmarInicial" aria-label="Mostrar contraseña"><i class="bi bi-eye"></i></button>
                    </div>
                </div>
                <asp:Button ID="btnCrearAdministrador" runat="server" Text="Crear superadministrador" CssClass="btn btn-primary access-primary w-100" OnClick="btnCrearAdministrador_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlLogin" runat="server" Visible="false">
                <div class="mb-3">
                    <label class="form-label" for="txtUsuarioGeneral">Usuario o correo electronico</label>
                    <div class="input-group access-group">
                        <span class="input-group-text"><i class="bi bi-person"></i></span>
                        <asp:TextBox ID="txtUsuarioGeneral" runat="server" MaxLength="254" CssClass="form-control access-control" autocomplete="off" data-no-autofill="true" placeholder="Usuario o correo" />
                    </div>
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtContraseaGeneral">Contraseña</label>
                    <div class="input-group access-group">
                        <span class="input-group-text"><i class="bi bi-lock"></i></span>
                        <asp:TextBox ID="txtContrasenaGeneral" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="off" data-no-autofill="true" placeholder="Tu contraseña" />
                        <button type="button" class="btn" id="btnVerClave" aria-label="Mostrar u ocultar contraseña"><i class="bi bi-eye"></i></button>
                    </div>
                </div>
                <asp:Button ID="btnIngresar" runat="server" Text="INICIAR SESION" CssClass="btn btn-primary access-primary w-100 mt-2" OnClick="btnIngresar_Click" />
                <asp:LinkButton ID="btnMostrarRegistro" runat="server" CssClass="btn btn-link access-link w-100 mt-2" Text="Crear una cuenta de usuario" OnClick="btnMostrarRegistro_Click" Visible="false" CausesValidation="false" />
                <p class="access-note text-center mt-2 mb-0">Si olvidaste tu contraseña, solicita ayuda a la junta directiva.</p>
                <asp:LinkButton ID="btnOlvideContrasenaUsuario" runat="server" CssClass="btn btn-link access-link w-100" Text="Olvide mi contraseña" OnClick="btnMostrarRecuperacion_Click" CausesValidation="false" />
            </asp:Panel>

            <asp:Panel ID="pnlSegundoFactor" runat="server" Visible="false">
                <h2 class="h5 access-title fw-bold text-center mb-3">Confirma tu acceso</h2>
                <p class="access-note text-center">Enviamos un código de un solo uso al correo de la cuenta administrativa. Vence en 5 minutos.</p>
                <div class="mb-3">
                    <label class="form-label" for="txtCodigoSegundoFactor">Código de seguridad</label>
                    <asp:TextBox ID="txtCodigoSegundoFactor" runat="server" MaxLength="6" CssClass="form-control access-control text-center" autocomplete="one-time-code" inputmode="numeric" placeholder="000000" />
                </div>
                <asp:Button ID="btnVerificarSegundoFactor" runat="server" Text="CONFIRMAR E INGRESAR" CssClass="btn btn-primary access-primary w-100 mt-2" OnClick="btnVerificarSegundoFactor_Click" />
                <asp:LinkButton ID="btnCancelarSegundoFactor" runat="server" CssClass="btn btn-link access-link w-100 mt-2" Text="Cancelar y volver" OnClick="btnCancelarSegundoFactor_Click" CausesValidation="false" />
            </asp:Panel>

            <asp:Panel ID="pnlRecuperarContrasena" runat="server" Visible="false">
                <h2 class="h5 access-title fw-bold">Recuperar contraseña</h2>
                <p class="access-note">Escribe el correo de tu cuenta. Si existe, enviaremos un enlace de un solo uso que vence en 30 minutos.</p>
                <div class="mb-3">
                    <label class="form-label" for="txtCorreoRecuperar">Correo electronico</label>
                    <asp:TextBox ID="txtCorreoRecuperar" runat="server" TextMode="Email" MaxLength="254" CssClass="form-control access-control" autocomplete="email" />
                </div>
                <asp:Button ID="btnSolicitarRecuperacion" runat="server" Text="Enviar enlace" CssClass="btn btn-primary access-primary w-100" OnClick="btnSolicitarRecuperacion_Click" />
                <asp:LinkButton ID="btnVolverDesdeRecuperacion" runat="server" CssClass="btn btn-link access-link w-100 mt-2" Text="Volver a iniciar sesion" OnClick="btnVolverDesdeRecuperacion_Click" CausesValidation="false" />
            </asp:Panel>

            <asp:Panel ID="pnlRestablecerContrasena" runat="server" Visible="false">
                <h2 class="h5 access-title fw-bold">Crear nueva contraseña</h2>
                <p class="access-note">Usa al menos 10 caracteres. El enlace se desactivara despues de guardar.</p>
                <asp:HiddenField ID="hfTokenRecuperacion" runat="server" />
                <div class="mb-3">
                    <label class="form-label" for="txtContrasenaRestablecer">Nueva contraseña</label>
                    <asp:TextBox ID="txtContrasenaRestablecer" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="new-password" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtConfirmarRestablecer">Confirmar contraseña</label>
                    <asp:TextBox ID="txtConfirmarRestablecer" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="new-password" />
                </div>
                <asp:Button ID="btnGuardarRestablecimiento" runat="server" Text="Guardar contraseña" CssClass="btn btn-primary access-primary w-100" OnClick="btnGuardarRestablecimiento_Click" />
                <a class="btn btn-outline-secondary w-100 mt-2" href="<%= ResolveUrl("~/Vistas/Acceso.aspx") %>">Cancelar y volver al acceso</a>
            </asp:Panel>

            <asp:Panel ID="pnlRegistro" runat="server" Visible="false">
                <h2 class="h5 access-title fw-bold">Crear una cuenta</h2>
                <p class="access-note">La cuenta nueva permite consultar la liga; no puede editar resultados ni equipos.</p>
                <div class="mb-3">
                    <label class="form-label" for="txtCorreoRegistro">Correo electronico</label>
                    <asp:TextBox ID="txtCorreoRegistro" runat="server" TextMode="Email" MaxLength="254" CssClass="form-control access-control" autocomplete="email" />
                </div>
                <asp:Button ID="btnVerificarCorreo" runat="server" Text="Comprobar correo" CssClass="btn btn-outline-primary w-100" OnClick="btnVerificarCorreo_Click" CausesValidation="false" />
                <asp:Panel ID="pnlDatosRegistro" runat="server" Visible="false" CssClass="mt-3">
                    <div class="mb-3">
                        <label class="form-label" for="txtNombreRegistro">Nombre para mostrar</label>
                        <asp:TextBox ID="txtNombreRegistro" runat="server" MaxLength="120" CssClass="form-control access-control" autocomplete="name" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtUsuarioRegistro">Usuario</label>
                        <asp:TextBox ID="txtUsuarioRegistro" runat="server" MaxLength="60" CssClass="form-control access-control" autocomplete="username" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtContrasenaRegistro">Contraseña (minimo 10 caracteres)</label>
                        <div class="input-group access-group">
                            <asp:TextBox ID="txtContrasenaRegistro" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="new-password" />
                            <button type="button" class="btn" id="btnVerClaveRegistro" aria-label="Mostrar contraseña"><i class="bi bi-eye"></i></button>
                        </div>
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="txtConfirmarContrasenaRegistro">Confirmar contraseña</label>
                        <div class="input-group access-group">
                            <asp:TextBox ID="txtConfirmarContrasenaRegistro" runat="server" TextMode="Password" MaxLength="200" CssClass="form-control access-control" autocomplete="new-password" />
                            <button type="button" class="btn" id="btnVerClaveConfirmar" aria-label="Mostrar contraseña"><i class="bi bi-eye"></i></button>
                        </div>
                    </div>
                    <asp:Button ID="btnRegistrarUsuario" runat="server" Text="REGISTRAR USUARIO" CssClass="btn btn-primary access-primary w-100" OnClick="btnRegistrarUsuario_Click" />
                </asp:Panel>
                <asp:LinkButton ID="btnVolverLogin" runat="server" CssClass="btn btn-link access-link w-100 mt-2" Text="Volver al inicio de sesion" OnClick="btnVolverLogin_Click" CausesValidation="false" />
            </asp:Panel>

            <a class="btn btn-outline-secondary w-100 mt-3" href="<%= ResolveUrl("~/Vistas/Home.aspx") %>"><i class="bi bi-box-arrow-left me-1"></i>Salir al portal</a>
            <p class="access-note text-center mt-4 mb-0">Categorias Mayor e Intermedia · Santa Cruz de Yojoa</p>
        </main>
    </div>

    <script>
        (function () {
            function enlazarVisibilidad(idBoton, idCampo) {
                var button = document.getElementById(idBoton);
                var password = document.getElementById(idCampo);
                if (!button || !password) return;
                button.addEventListener('click', function () {
                    var mostrar = password.type === 'password';
                    password.type = mostrar ? 'text' : 'password';
                    button.setAttribute('aria-label', mostrar ? 'Ocultar contraseña' : 'Mostrar contraseña');
                    button.innerHTML = mostrar ? '<i class="bi bi-eye-slash"></i>' : '<i class="bi bi-eye"></i>';
                });
            }
            enlazarVisibilidad('btnVerClave', '<%= txtContrasenaGeneral.ClientID %>');
            enlazarVisibilidad('btnVerClaveInicial', '<%= txtNuevaContrasena.ClientID %>');
            enlazarVisibilidad('btnVerClaveConfirmarInicial', '<%= txtConfirmarNuevaContrasena.ClientID %>');
            enlazarVisibilidad('btnVerClaveRegistro', '<%= txtContrasenaRegistro.ClientID %>');
            enlazarVisibilidad('btnVerClaveConfirmar', '<%= txtConfirmarContrasenaRegistro.ClientID %>');
        })();
    </script>
</asp:Content>
