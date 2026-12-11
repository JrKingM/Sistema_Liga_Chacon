<%@ Page Title="Ayuda y guías | Liga Arnaldo Chacón Soto" Language="C#" MasterPageFile="~/Vistas/Plantilla.Master" AutoEventWireup="true" CodeBehind="Ayuda.aspx.cs" Inherits="SistemaLigaChacon.Vistas.Ayuda" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <meta name="description" content="Manual y tutoriales para usar el portal de la Liga Arnaldo Chacón Soto." />
    <style>
        .ayuda-intro { max-width: 900px; }
        .ayuda-guia { border: 1px solid #d8e3dd; border-radius: .65rem; background: #fff; }
        .ayuda-guia summary { padding: .9rem 1rem; color: #07563e; font-weight: 700; cursor: pointer; }
        .ayuda-guia[open] summary { border-bottom: 1px solid #e3ebe6; }
        .ayuda-guia .guia-contenido { padding: 1rem; }
        .ayuda-pdf { width: 100%; height: min(78vh, 900px); min-height: 520px; border: 1px solid #d8e3dd; border-radius: .5rem; }
        .paso-numero { display: inline-grid; width: 1.7rem; height: 1.7rem; place-items: center; border-radius: 50%; background: #e6f2ec; color: #07563e; font-weight: 700; margin-right: .4rem; }
        @media(max-width:575.98px) { .ayuda-pdf { min-height: 440px; height: 65vh; } }
    </style>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContenedorPrincipal" runat="server">
    <div class="app-content-header">
        <div class="container-fluid">
            <h1 class="mb-1">Ayuda y guías</h1>
            <p class="text-secondary ayuda-intro mb-0">Encuentra instrucciones para consultar la información de la liga, crear tu cuenta, valorar equipos y dejar comentarios.</p>
        </div>
    </div>

    <section class="app-content">
        <div class="container-fluid">
            <div class="card card-outline card-success">
                <div class="card-header"><h2 class="card-title">¿Qué puedes hacer?</h2></div>
                <div class="card-body">
                    <div class="row g-3">
                        <div class="col-12 col-md-4"><div class="ayuda-guia h-100 p-3"><h3 class="h5">Visitante o usuario</h3><p class="mb-0">Consulta equipos, tabla, partidos y alineaciones. Con una cuenta de usuario también puedes valorar y comentar la ficha de un equipo.</p></div></div>
                        <asp:Panel ID="pnlResumenAdministrador" runat="server" CssClass="col-12 col-md-4"><div class="ayuda-guia h-100 p-3"><h3 class="h5">Administrador</h3><p class="mb-0">Gestiona representantes y puede crear la programación de partidos e ingresar o corregir marcadores.</p></div></asp:Panel>
                        <asp:Panel ID="pnlResumenRepresentante" runat="server" CssClass="col-12 col-md-4"><div class="ayuda-guia h-100 p-3"><h3 class="h5">Representante</h3><p class="mb-0">Administra el equipo que tiene asignado. No puede modificar otros equipos.</p></div></asp:Panel>
                    </div>
                </div>
            </div>

            <h2 class="h4 mt-4">Tutoriales</h2>
            <div class="d-grid gap-2">
                <details class="ayuda-guia"><summary>Entrar, crear una cuenta o recuperar el acceso</summary><div class="guia-contenido"><ol><li>Abre <strong>Acceso</strong> desde el menú.</li><li>Escribe tu usuario o correo y contraseña y presiona <strong>Iniciar sesión</strong>.</li><li>Si todavía no tienes cuenta, selecciona <strong>Crear una cuenta</strong> y completa los datos solicitados.</li><li>Para recuperar el acceso usa <strong>Olvidé mi contraseña</strong> y sigue los pasos de la pantalla.</li></ol></div></details>
                <asp:Panel ID="pnlGuiasAdministrador" runat="server">
                <details class="ayuda-guia"><summary>Crear un usuario o representante</summary><div class="guia-contenido"><ol><li>Inicia sesión y abre <strong>Administración → Usuarios</strong>.</li><li>Completa nombre, usuario, correo de seguridad y contraseña.</li><li>Elige el rol permitido. Un Administrador puede crear Representantes; el Superadministrador gestiona los roles globales.</li><li>Si el rol es Representante, selecciona el equipo al que pertenece.</li><li>Presiona <strong>Crear</strong> y revisa la fila nueva. El representante solo tendrá acceso a su equipo.</li><li>Usa Activar/Desactivar cuando necesites suspender temporalmente una cuenta. La eliminación puede estar restringida por el historial relacionado.</li></ol></div></details>
                <details class="ayuda-guia"><summary>Crear el calendario y registrar resultados</summary><div class="guia-contenido"><ol><li>Abre <strong>Administración → Calendario y resultados</strong>.</li><li>Selecciona competencia, jornada, equipo local, equipo visitante, fecha, hora y cancha.</li><li>Presiona <strong>Guardar partido</strong>. Repite el proceso para cada encuentro de la jornada; el sistema prepara las jornadas, pero no genera automáticamente todos los cruces.</li><li>Cuando termine el encuentro, localiza la fila del partido e ingresa los goles local y visitante.</li><li>Presiona <strong>Guardar resultado</strong> y verifica el marcador en la vista pública.</li><li>La tabla se recalcula desde los resultados finalizados.</li></ol></div></details>
                </asp:Panel>
                <asp:Panel ID="pnlGuiasGestionEquipo" runat="server">
                <details class="ayuda-guia"><summary>Registrar un equipo y agregar jugadores</summary><div class="guia-contenido"><ol><li>Abre <strong>Administración → Administrar equipos</strong>.</li><li>Selecciona la categoría o competencia y llena código, nombre y datos del equipo.</li><li>Adjunta el escudo si corresponde y guarda.</li><li>En <strong>Plantilla del equipo</strong>, elige el equipo autorizado y escribe nombres, apellidos y dorsal.</li><li>Presiona <strong>Agregar jugador</strong>. El dorsal debe ser de 1 a 99 y no repetirse dentro de esa plantilla.</li><li>Si aparece el aviso de dorsal repetido, selecciona otro número. Confirma que el jugador figure en la lista antes de continuar.</li></ol></div></details>
                <details class="ayuda-guia"><summary>Preparar una alineación</summary><div class="guia-contenido"><ol><li>Verifica que el equipo tenga jugadores registrados y que el partido exista.</li><li>Abre <strong>Alineaciones</strong> y elige el partido y equipo que puedes gestionar.</li><li>Selecciona formación, jugador y posición. Indica si será titular o suplente.</li><li>Guarda cada cambio y revisa la cancha antes de salir.</li><li>Si no aparece el equipo, pide al administrador que compruebe la asignación de tu cuenta.</li></ol></div></details>
                </asp:Panel>
                <asp:Panel ID="pnlGuiasSanciones" runat="server">
                <details class="ayuda-guia"><summary>Registrar una tarjeta o sanción (Administrador)</summary><div class="guia-contenido"><ol><li>Abre <strong>Administración → Sanciones</strong>.</li><li>Selecciona competencia, partido, equipo y jugador.</li><li>Elige tarjeta amarilla o roja e ingresa minuto y detalle si corresponde.</li><li>Guarda y confirma el registro en la lista. La aplicación registra la sanción manualmente; no calcula suspensiones acumuladas automáticamente.</li></ol></div></details>
                </asp:Panel>
                <details class="ayuda-guia"><summary>Valorar y comentar un equipo</summary><div class="guia-contenido"><ol><li>Abre <strong>Equipos</strong> y entra a la ficha de un club.</li><li>Inicia sesión o crea una cuenta si todavía no tienes una.</li><li>Selecciona una puntuación de 1 a 5 estrellas y guarda.</li><li>Escribe un comentario respetuoso y presiona <strong>Publicar comentario</strong>.</li><li>Si cambias de opinión, vuelve a la misma ficha para actualizar tu valoración según las opciones que aparecen.</li></ol></div></details>
                <details class="ayuda-guia"><summary>Usar el sitio desde el teléfono</summary><div class="guia-contenido"><ul><li>Abre el menú lateral para cambiar de sección.</li><li>Desplázate dentro de tablas anchas para leer todas las columnas.</li><li>En Alineaciones revisa las filas y los nombres antes de guardar.</li><li>En un teléfono compartido, cierra sesión al terminar y no guardes la contraseña.</li></ul></div></details>
            </div>

            <div class="card card-outline card-primary mt-4">
                <div class="card-header"><h2 class="card-title">Manuales en PDF</h2></div>
                <div class="card-body">
                    <asp:Panel ID="pnlManualAdministrador" runat="server">
                    <h3 class="h5">Manual del administrador</h3>
                    <p>Guía paso a paso para representantes, equipos y jugadores, calendario, resultados, alineaciones y sanciones.</p>
<p><a class="btn btn-primary" href="../Documentos/Manual_Administrador.pdf" target="_blank" rel="noopener">Abrir o descargar guía del administrador</a></p>
<iframe class="ayuda-pdf mb-4" src="../Documentos/Manual_Administrador.pdf#view=FitH" title="Manual del administrador"></iframe>
                    <hr />
                    </asp:Panel>
                    <h3 class="h5">Manual para usuarios</h3>
                    <p>Explica cómo consultar la liga, iniciar sesión, valorar y comentar equipos, y resolver problemas comunes.</p>
<p><a class="btn btn-outline-primary" href="<%= ResolveUrl("~/Documentos/Manual_Usuario.pdf") %>" target="_blank" rel="noopener">Abrir o descargar guía de usuario</a></p>
<iframe class="ayuda-pdf" src="<%= ResolveUrl("~/Documentos/Manual_Usuario.pdf") %>#view=FitH" title="Manual de usuario del portal"></iframe>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
