using System;
using System.Web.SessionState;
using System.Web.UI;
using SistemaLigaChacon.Datos;

namespace SistemaLigaChacon.Logica
{
    public static class SeguridadWeb
    {
        // Identifica al superadministrador, que puede administrar cuentas.
        public static bool EsSuperadministrador(HttpSessionState sesion)
        {
            return sesion != null && String.Equals(
                Convert.ToString(sesion["Rol"]),
                "Superadministrador",
                StringComparison.OrdinalIgnoreCase);
        }

        // El superadministrador conserva los permisos administrativos globales.
        public static bool EsAdministrador(HttpSessionState sesion)
        {
            return EsSuperadministrador(sesion) || (sesion != null && String.Equals(
                    Convert.ToString(sesion["Rol"]),
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase));
        }

        public static bool EsRepresentante(HttpSessionState sesion)
        {
            return sesion != null && String.Equals(Convert.ToString(sesion["Rol"]), "Representante", StringComparison.OrdinalIgnoreCase);
        }

        public static bool PuedeGestionarEquipos(HttpSessionState sesion)
        {
            return EsAdministrador(sesion) || EsRepresentante(sesion);
        }

        public static bool RequerirGestionEquipo(Page pagina)
        {
            if (RefrescarSesion(pagina) && PuedeGestionarEquipos(pagina.Session)) return true;
            pagina.Response.Redirect(pagina.ResolveUrl("~/Vistas/Acceso.aspx"), true);
            return false;
        }

        // Las valoraciones y comentarios publicos son para cuentas de usuario,
        // no para cuentas administrativas.
        public static bool EsUsuario(HttpSessionState sesion)
        {
            int usuarioId;
            return sesion != null && Int32.TryParse(
                    Convert.ToString(sesion["UsuarioId"]), out usuarioId) && usuarioId > 0 &&
                String.Equals(Convert.ToString(sesion["Rol"]), "Usuario",
                    StringComparison.OrdinalIgnoreCase);
        }

        // Permite las tareas administrativas del torneo al administrador y al superadministrador.
        public static bool RequerirAdministrador(Page pagina)
        {
            if (RefrescarSesion(pagina) && EsAdministrador(pagina.Session)) return true;
            pagina.Response.Redirect(pagina.ResolveUrl("~/Vistas/Acceso.aspx"), true);
            return false;
        }

        // Restringe las funciones de cuentas al rol de mayor privilegio.
        public static bool RequerirSuperadministrador(Page pagina)
        {
            if (RefrescarSesion(pagina) && EsSuperadministrador(pagina.Session)) return true;
            pagina.Response.Redirect(
                pagina.ResolveUrl("~/Vistas/Acceso.aspx"),
                true);
            return false;
        }

        // Permite ampliar paginas de solo lectura para usuarios autenticados.
        public static bool RequerirSesion(Page pagina)
        {
            if (RefrescarSesion(pagina)) return true;
            pagina.Response.Redirect(pagina.ResolveUrl("~/Vistas/Acceso.aspx"), true);
            return false;
        }

        public static bool RefrescarSesion(Page pagina)
        {
            int id;
            if (pagina.Session == null || !Int32.TryParse(Convert.ToString(pagina.Session["UsuarioId"]), out id) || id<=0) return false;
            CuentaUsuario cuenta = UsuarioRepository.ObtenerCuentaActiva(id);
            if (cuenta == null) { pagina.Session.Clear(); return false; }
            pagina.Session["Rol"] = cuenta.Rol;
            pagina.Session["EquipoId"] = cuenta.EquipoId;
            pagina.Session["NombreMostrar"] = cuenta.NombreMostrar;
            return true;
        }
    }
}
