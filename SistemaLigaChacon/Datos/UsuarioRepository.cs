using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using SistemaLigaChacon.Logica;

namespace SistemaLigaChacon.Datos
{
    /// <summary>Gestiona cuentas, roles y verificacion segura de contrasenas.</summary>
    public static class UsuarioRepository
    {
        private const int Iteraciones = 120000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static bool HayUsuarios()
        {
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Usuarios) THEN 1 ELSE 0 END", cn))
            {
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static bool HaySuperadministrador()
        {
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand("SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Usuarios WHERE Rol='SUPERADMINISTRADOR') THEN 1 ELSE 0 END", cn))
            { cn.Open(); return Convert.ToInt32(cmd.ExecuteScalar()) == 1; }
        }

        public static CuentaUsuario ObtenerCuentaActiva(int usuarioId)
        {
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand("SELECT UsuarioId,NombreMostrar,Rol,EquipoId,CorreoElectronico FROM dbo.Usuarios WHERE UsuarioId=@Id AND Activo=1",cn))
            {
                cmd.Parameters.Add("@Id",SqlDbType.Int).Value=usuarioId; cn.Open(); using(var r=cmd.ExecuteReader(CommandBehavior.SingleRow))
                { if(!r.Read()) return null; return new CuentaUsuario { UsuarioId=usuarioId, NombreMostrar=Convert.ToString(r["NombreMostrar"]), Rol=TraducirRol(Convert.ToString(r["Rol"])), EquipoId=r["EquipoId"]==DBNull.Value?0:Convert.ToInt32(r["EquipoId"]), CorreoElectronico=r["CorreoElectronico"]==DBNull.Value?null:Convert.ToString(r["CorreoElectronico"]) }; }
            }
        }

        public static bool RepresentanteEsDelEquipo(int usuarioId, int inscripcionEquipoId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
SELECT 1 FROM dbo.Usuarios u JOIN dbo.EquipoInscripciones ei ON ei.EquipoId=u.EquipoId
WHERE u.UsuarioId=@UsuarioId AND u.Rol='REPRESENTANTE' AND u.Activo=1 AND ei.InscripcionEquipoId=@InscripcionId) THEN 1 ELSE 0 END";
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand(sql,cn))
            { cmd.Parameters.Add("@UsuarioId",SqlDbType.Int).Value=usuarioId; cmd.Parameters.Add("@InscripcionId",SqlDbType.Int).Value=inscripcionEquipoId; cn.Open(); return Convert.ToInt32(cmd.ExecuteScalar())==1; }
        }

        public static bool RepresentanteEsEquipo(int usuarioId, int equipoId)
        {
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand("SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Usuarios WHERE UsuarioId=@U AND EquipoId=@E AND Rol='REPRESENTANTE' AND Activo=1) THEN 1 ELSE 0 END",cn))
            { cmd.Parameters.Add("@U",SqlDbType.Int).Value=usuarioId; cmd.Parameters.Add("@E",SqlDbType.Int).Value=equipoId; cn.Open(); return Convert.ToInt32(cmd.ExecuteScalar())==1; }
        }

        public static string CrearCodigoSegundoFactor(int usuarioId)
        {
            byte[] bytes = new byte[4]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string codigo = (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6", CultureInfo.InvariantCulture);
            const string sql = @"SET XACT_ABORT ON; BEGIN TRANSACTION;
DELETE dbo.CodigosAccesoAdministrativo WHERE UsuarioId=@Id AND (UsadoEn IS NOT NULL OR ExpiraEn<=SYSUTCDATETIME());
UPDATE dbo.CodigosAccesoAdministrativo SET UsadoEn=SYSUTCDATETIME() WHERE UsuarioId=@Id AND UsadoEn IS NULL;
INSERT dbo.CodigosAccesoAdministrativo(UsuarioId,CodigoHash,ExpiraEn) VALUES(@Id,@Hash,DATEADD(MINUTE,5,SYSUTCDATETIME()));
COMMIT TRANSACTION;";
            using (var cn = ConexionBD.CrearConexion()) using (var cmd = new SqlCommand(sql, cn))
            { cmd.Parameters.Add("@Id", SqlDbType.Int).Value = usuarioId; cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = HashToken(codigo); cn.Open(); cmd.ExecuteNonQuery(); }
            return codigo;
        }

        public static bool ValidarCodigoSegundoFactor(int usuarioId, string codigo)
        {
            if (String.IsNullOrWhiteSpace(codigo) || codigo.Length != 6) return false;
            const string sql = @"SET XACT_ABORT ON; BEGIN TRANSACTION;
DECLARE @CodigoId INT;
SELECT TOP(1) @CodigoId=CodigoId FROM dbo.CodigosAccesoAdministrativo WITH(UPDLOCK,ROWLOCK)
WHERE UsuarioId=@Id AND CodigoHash=@Hash AND UsadoEn IS NULL AND ExpiraEn>SYSUTCDATETIME() ORDER BY CodigoId DESC;
IF @CodigoId IS NOT NULL UPDATE dbo.CodigosAccesoAdministrativo SET UsadoEn=SYSUTCDATETIME() WHERE CodigoId=@CodigoId;
COMMIT TRANSACTION; SELECT CASE WHEN @CodigoId IS NULL THEN 0 ELSE 1 END;";
            using (var cn = ConexionBD.CrearConexion()) using (var cmd = new SqlCommand(sql, cn))
            { cmd.Parameters.Add("@Id", SqlDbType.Int).Value = usuarioId; cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = HashToken(codigo); cn.Open(); return Convert.ToInt32(cmd.ExecuteScalar()) == 1; }
        }

        public static void CancelarCodigosSegundoFactor(int usuarioId)
        {
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand("UPDATE dbo.CodigosAccesoAdministrativo SET UsadoEn=SYSUTCDATETIME() WHERE UsuarioId=@Id AND UsadoEn IS NULL",cn))
            { cmd.Parameters.Add("@Id",SqlDbType.Int).Value=usuarioId; cn.Open(); cmd.ExecuteNonQuery(); }
        }

        /// <summary>Busca una cuenta activa y devuelve sus datos solo si la contrasena coincide.</summary>
        public static CuentaUsuario Autenticar(string usuarioOCorreo, string contrasena)
        {
            const string sql = @"SELECT TOP (1) UsuarioId, NombreMostrar, Rol, PasswordHash, EquipoId, CorreoElectronico
FROM dbo.Usuarios
WHERE (NombreUsuario=@Identificador OR CorreoElectronico=@Identificador)
  AND Activo=1;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@Identificador", SqlDbType.NVarChar, 254).Value = (usuarioOCorreo ?? String.Empty).Trim();
                cn.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!rd.Read() || !VerificarContrasena(contrasena, Convert.ToString(rd["PasswordHash"]))) return null;
                    string rol = Convert.ToString(rd["Rol"]);
                    return new CuentaUsuario
                    {
                        UsuarioId = Convert.ToInt32(rd["UsuarioId"]),
                        NombreMostrar = Convert.ToString(rd["NombreMostrar"]),
                        Rol = TraducirRol(rol),
                        EquipoId = rd["EquipoId"] == DBNull.Value ? 0 : Convert.ToInt32(rd["EquipoId"]),
                        CorreoElectronico = rd["CorreoElectronico"] == DBNull.Value ? null : Convert.ToString(rd["CorreoElectronico"])
                    };
                }
            }
        }

        public static bool HayAdministradorActivo()
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
    SELECT 1 FROM dbo.Usuarios
    WHERE Activo=1 AND Rol IN ('SUPERADMINISTRADOR','ADMINISTRADOR'))
THEN 1 ELSE 0 END;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static bool ExisteCorreo(string correoElectronico)
        {
            string correo = NormalizarCorreo(correoElectronico);
            const string sql = @"SELECT CASE WHEN EXISTS (
    SELECT 1 FROM dbo.Usuarios WHERE CorreoElectronico=@Correo)
THEN 1 ELSE 0 END;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = correo;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static string CrearTokenRecuperacion(string correoElectronico)
        {
            string correo = NormalizarCorreo(correoElectronico);
            byte[] aleatorio = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(aleatorio);
            string token = Convert.ToBase64String(aleatorio).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            byte[] hash = HashToken(token);

            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @UsuarioId INT;
SELECT TOP (1) @UsuarioId=UsuarioId
FROM dbo.Usuarios WITH (UPDLOCK, HOLDLOCK)
WHERE CorreoElectronico=@Correo AND Activo=1;
IF @UsuarioId IS NOT NULL
BEGIN
    UPDATE dbo.RecuperacionesContrasena
    SET UsadoEn=SYSUTCDATETIME()
    WHERE UsuarioId=@UsuarioId AND UsadoEn IS NULL;
    INSERT dbo.RecuperacionesContrasena(TokenHash,UsuarioId,ExpiraEn)
    VALUES(@TokenHash,@UsuarioId,DATEADD(MINUTE,30,SYSUTCDATETIME()));
END;
COMMIT TRANSACTION;
SELECT @UsuarioId;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = correo;
                cmd.Parameters.Add("@TokenHash", SqlDbType.Binary, 32).Value = hash;
                cn.Open();
                object id = cmd.ExecuteScalar();
                return id == null || id == DBNull.Value ? null : token;
            }
        }

        public static bool TokenRecuperacionValido(string token)
        {
            if (String.IsNullOrWhiteSpace(token) || token.Length > 100) return false;
            const string sql = @"SELECT CASE WHEN EXISTS (
    SELECT 1 FROM dbo.RecuperacionesContrasena
    WHERE TokenHash=@TokenHash AND UsadoEn IS NULL AND ExpiraEn>SYSUTCDATETIME())
THEN 1 ELSE 0 END;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@TokenHash", SqlDbType.Binary, 32).Value = HashToken(token);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static void RestablecerContrasena(string token, string contrasenaNueva, string direccionIp)
        {
            if (String.IsNullOrWhiteSpace(token) || token.Length > 100)
                throw new ArgumentException("El enlace de recuperacion no es valido o ya vencio.");
            if (String.IsNullOrEmpty(contrasenaNueva) || contrasenaNueva.Length < 10 || contrasenaNueva.Length > 200)
                throw new ArgumentException("La nueva contrasena debe tener entre 10 y 200 caracteres.");

            byte[] hashToken = HashToken(token);
            string passwordHash = CrearHash(contrasenaNueva);
            const string sql = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @UsuarioId INT;
SELECT @UsuarioId=UsuarioId
FROM dbo.RecuperacionesContrasena WITH (UPDLOCK,ROWLOCK)
WHERE TokenHash=@TokenHash AND UsadoEn IS NULL AND ExpiraEn>SYSUTCDATETIME();
IF @UsuarioId IS NULL
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50020, 'El enlace de recuperacion no es valido o ya vencio.', 1;
END;
UPDATE dbo.Usuarios SET PasswordHash=@PasswordHash WHERE UsuarioId=@UsuarioId AND Activo=1;
IF @@ROWCOUNT<>1
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50021, 'No se pudo actualizar la cuenta.', 1;
END;
UPDATE dbo.RecuperacionesContrasena SET UsadoEn=SYSUTCDATETIME() WHERE TokenHash=@TokenHash;
UPDATE dbo.RecuperacionesContrasena SET UsadoEn=SYSUTCDATETIME()
WHERE UsuarioId=@UsuarioId AND UsadoEn IS NULL;
INSERT dbo.BitacoraAdministrativa(UsuarioId,Accion,Entidad,EntidadId,Detalle,DireccionIP)
VALUES(@UsuarioId,'RESTABLECER_CONTRASENA','Usuario',@UsuarioId,N'Contrasena restablecida mediante enlace de un solo uso',@IP);
COMMIT TRANSACTION;";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@TokenHash", SqlDbType.Binary, 32).Value = hashToken;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                cmd.Parameters.Add("@IP", SqlDbType.VarChar, 45).Value =
                    String.IsNullOrWhiteSpace(direccionIp) ? (object)DBNull.Value : direccionIp.Substring(0, Math.Min(45, direccionIp.Length));
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static byte[] HashToken(string token)
        {
            using (var sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(token ?? String.Empty));
        }

        /// <summary>Crea el superadministrador inicial si la tabla aun esta vacia.</summary>
        public static void CrearPrimerAdministrador(
            string nombreMostrar, string usuario, string correoElectronico, string contrasena)
        {
            CrearCuenta(nombreMostrar, usuario, contrasena,
                "SUPERADMINISTRADOR", true, correoElectronico);
        }

        /// <summary>Crea una cuenta de administrador o de usuario de consulta.</summary>
        public static int CrearUsuario(
            string nombreMostrar,
            string usuario,
            string contrasena,
            string rol,
            string correoElectronico,
            int equipoId = 0)
        {
            if (rol != "ADMINISTRADOR" && rol != "USUARIO" && rol != "REPRESENTANTE")
                throw new ArgumentException("Rol de cuenta no permitido.");
            if (rol == "REPRESENTANTE" && equipoId <= 0) throw new ArgumentException("Selecciona el equipo del representante.");
            if ((rol == "ADMINISTRADOR" || rol == "REPRESENTANTE") && String.IsNullOrWhiteSpace(correoElectronico))
                throw new ArgumentException("Las cuentas administrativas y representantes requieren un correo para el código de seguridad.");
            return CrearCuenta(nombreMostrar, usuario, contrasena, rol, false, correoElectronico, equipoId);
        }

        /// <summary>Crea una cuenta publica con permisos unicamente de lectura.</summary>
        public static int CrearUsuarioPublico(
            string nombreMostrar, string correoElectronico,
            string usuario, string contrasena)
        {
            string correo = NormalizarCorreo(correoElectronico);
            return CrearCuenta(nombreMostrar, usuario, contrasena, "USUARIO", false, correo, 0);
        }

        public static DataTable ObtenerUsuarios()
        {
            const string sql = @"SELECT UsuarioId, NombreUsuario, NombreMostrar,
CASE Rol
    WHEN 'SUPERADMINISTRADOR' THEN N'Superadministrador'
    WHEN 'ADMINISTRADOR' THEN N'Administrador'
    WHEN 'REPRESENTANTE' THEN N'Representante'
    ELSE N'Usuario'
END AS Rol,
Activo, CreadoEn, EquipoId, CorreoElectronico, (SELECT Nombre FROM dbo.Equipos e WHERE e.EquipoId=u.EquipoId) AS NombreEquipo FROM dbo.Usuarios u ORDER BY NombreMostrar;";
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var da = new SqlDataAdapter(sql, cn)) da.Fill(tabla);
            return tabla;
        }

        public static DataTable ObtenerEquiposCuenta()
        {
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var da = new SqlDataAdapter("SELECT EquipoId, Nombre FROM dbo.Equipos WHERE Estado='ACTIVO' ORDER BY Nombre", cn)) da.Fill(tabla);
            return tabla;
        }

        public static void ActualizarCorreoCuenta(int usuarioId, string correoElectronico, bool superadministrador)
        {
            string correo = NormalizarCorreo(correoElectronico);
            const string sql = @"UPDATE dbo.Usuarios SET CorreoElectronico=@Correo
WHERE UsuarioId=@Id AND (@EsSuper=1 OR Rol='REPRESENTANTE');";
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand(sql,cn))
            { cmd.Parameters.Add("@Correo",SqlDbType.NVarChar,254).Value=correo; cmd.Parameters.Add("@Id",SqlDbType.Int).Value=usuarioId; cmd.Parameters.Add("@EsSuper",SqlDbType.Bit).Value=superadministrador; cn.Open(); if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("No se pudo actualizar el correo de la cuenta."); }
        }

        public static void CambiarEstadoCuenta(int usuarioId, bool activo, bool superadministrador)
        {
            const string sql = @"
IF EXISTS(SELECT 1 FROM dbo.Usuarios WHERE UsuarioId=@Id AND Rol='SUPERADMINISTRADOR' AND Activo=1)
 AND @Activo=0 AND (SELECT COUNT(*) FROM dbo.Usuarios WHERE Rol='SUPERADMINISTRADOR' AND Activo=1)<=1
 THROW 50007, 'No se puede desactivar el ultimo superadministrador activo.', 1;
UPDATE dbo.Usuarios SET Activo=@Activo WHERE UsuarioId=@Id AND Rol<>'SUPERADMINISTRADOR'
 AND (@EsSuper=1 OR Rol='REPRESENTANTE');";
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            { cmd.Parameters.Add("@Id", SqlDbType.Int).Value=usuarioId; cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value=activo; cmd.Parameters.Add("@EsSuper", SqlDbType.Bit).Value=superadministrador; cn.Open(); cmd.ExecuteNonQuery(); }
        }

        public static void EliminarCuenta(int usuarioId)
        {
            using (var cn=ConexionBD.CrearConexion()) using(var cmd=new SqlCommand("DELETE dbo.Usuarios WHERE UsuarioId=@Id AND Rol<>'SUPERADMINISTRADOR'",cn))
            { cmd.Parameters.Add("@Id",SqlDbType.Int).Value=usuarioId; cn.Open(); if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("La cuenta protegida o vinculada a registros no se puede eliminar; déjala inactiva."); }
        }

        /// <summary>Devuelve los datos visibles del perfil, omitiendo siempre el hash de la contrasena.</summary>
        public static DataTable ObtenerPerfil(int usuarioId)
        {
            const string sql = @"SELECT UsuarioId, NombreUsuario, CorreoElectronico,
       NombreMostrar, AvatarUrl,
       CASE Rol
           WHEN 'SUPERADMINISTRADOR' THEN N'Superadministrador'
           WHEN 'ADMINISTRADOR' THEN N'Administrador'
           ELSE N'Usuario'
       END AS Rol,
       CASE WHEN Activo = 1 THEN N'Activo' ELSE N'Inactivo' END AS Estado,
       CreadoEn
FROM dbo.Usuarios
WHERE UsuarioId = @UsuarioId;";
            var tabla = new DataTable();
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                da.Fill(tabla);
            }
            return tabla;
        }

        public static void ActualizarFotoPerfil(int usuarioId, string avatarUrl)
        {
            if (usuarioId <= 0 || String.IsNullOrWhiteSpace(avatarUrl) || avatarUrl.Length > 260)
                throw new ArgumentException("No se pudo guardar la foto de perfil.");

            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Usuarios SET AvatarUrl=@AvatarUrl WHERE UsuarioId=@UsuarioId AND Activo=1", cn))
            {
                cmd.Parameters.Add("@AvatarUrl", SqlDbType.NVarChar, 260).Value = avatarUrl;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("No se encontro una cuenta activa para actualizar.");
            }
        }

        /// <summary>Cambia la clave de la cuenta autenticada validando su clave actual.</summary>
        public static void CambiarContrasena(int usuarioId, string contrasenaActual, string contrasenaNueva)
        {
            if (usuarioId <= 0)
                throw new ArgumentException("La sesion no identifica una cuenta valida.");
            if (String.IsNullOrEmpty(contrasenaNueva) || contrasenaNueva.Length < 10 || contrasenaNueva.Length > 200)
                throw new ArgumentException("La nueva contrasena debe tener entre 10 y 200 caracteres.");
            if (String.Equals(contrasenaActual, contrasenaNueva, StringComparison.Ordinal))
                throw new ArgumentException("La nueva contrasena debe ser diferente a la actual.");

            using (var cn = ConexionBD.CrearConexion())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                string hashActual;
                using (var cmd = new SqlCommand(
                    "SELECT PasswordHash FROM dbo.Usuarios WITH (UPDLOCK, ROWLOCK) WHERE UsuarioId=@UsuarioId AND Activo=1",
                    cn, tx))
                {
                    cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    object valor = cmd.ExecuteScalar();
                    hashActual = valor == null || valor == DBNull.Value ? null : Convert.ToString(valor);
                }

                if (!VerificarContrasena(contrasenaActual, hashActual))
                {
                    tx.Rollback();
                    throw new ArgumentException("La contrasena actual no es correcta.");
                }

                using (var cmd = new SqlCommand(
                    "UPDATE dbo.Usuarios SET PasswordHash=@PasswordHash WHERE UsuarioId=@UsuarioId AND Activo=1",
                    cn, tx))
                {
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = CrearHash(contrasenaNueva);
                    cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        tx.Rollback();
                        throw new InvalidOperationException("No se pudo actualizar la contrasena de la cuenta.");
                    }
                }

                tx.Commit();
                }
            }
        }

        private static int CrearCuenta(
            string nombreMostrar,
            string usuario,
            string contrasena,
            string rol,
            bool soloSiVacia,
            string correoElectronico,
            int equipoId = 0)
        {
            ValidarCuenta(nombreMostrar, usuario, contrasena);
            string correo = String.IsNullOrWhiteSpace(correoElectronico)
                ? null
                : NormalizarCorreo(correoElectronico);
            string hash = CrearHash(contrasena);
            using (var cn = ConexionBD.CrearConexion())
            using (var cmd = new SqlCommand(@"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF @SoloSiVacia=1 AND EXISTS (SELECT 1 FROM dbo.Usuarios WITH (TABLOCKX, HOLDLOCK) WHERE Rol='SUPERADMINISTRADOR')
BEGIN ROLLBACK TRANSACTION; THROW 50002, 'La configuracion inicial ya fue completada.', 1; END;
IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario=@Usuario)
BEGIN ROLLBACK TRANSACTION; THROW 50003, 'Ese nombre de usuario ya existe.', 1; END;
IF @CorreoElectronico IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Usuarios WHERE CorreoElectronico=@CorreoElectronico)
BEGIN ROLLBACK TRANSACTION; THROW 50004, 'Ese correo electronico ya tiene una cuenta.', 1; END;
IF @Rol='USUARIO' AND NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Activo=1 AND Rol IN ('SUPERADMINISTRADOR','ADMINISTRADOR'))
BEGIN ROLLBACK TRANSACTION; THROW 50005, 'El registro de usuarios aun no esta habilitado.', 1; END;
IF @Rol='ADMINISTRADOR' AND EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Rol='ADMINISTRADOR')
BEGIN ROLLBACK TRANSACTION; THROW 50006, 'Ya existe una cuenta administradora.', 1; END;
INSERT dbo.Usuarios (NombreUsuario, CorreoElectronico, NombreMostrar, PasswordHash, Rol, Activo, EquipoId)
VALUES (@Usuario, @CorreoElectronico, @NombreMostrar, @PasswordHash, @Rol, 1, NULLIF(@EquipoId,0));
DECLARE @UsuarioCreado INT=CAST(SCOPE_IDENTITY() AS INT);
COMMIT TRANSACTION;
SELECT @UsuarioCreado;", cn))
            {
                cmd.Parameters.Add("@SoloSiVacia", SqlDbType.Bit).Value = soloSiVacia;
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 60).Value = usuario.Trim();
                cmd.Parameters.Add("@NombreMostrar", SqlDbType.NVarChar, 120).Value = nombreMostrar.Trim();
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = hash;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 25).Value = rol;
                cmd.Parameters.Add("@CorreoElectronico", SqlDbType.NVarChar, 254).Value =
                    (object)correo ?? DBNull.Value;
                cmd.Parameters.Add("@EquipoId", SqlDbType.Int).Value = equipoId;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static string TraducirRol(string rol)
        {
            if (rol == "SUPERADMINISTRADOR") return "Superadministrador";
            if (rol == "ADMINISTRADOR") return "Administrador";
            if (rol == "REPRESENTANTE") return "Representante";
            return "Usuario";
        }

        private static void ValidarCuenta(string nombreMostrar, string usuario, string contrasena)
        {
            if (String.IsNullOrWhiteSpace(nombreMostrar) || nombreMostrar.Trim().Length > 120)
                throw new ArgumentException("Escribe un nombre para mostrar (maximo 120 caracteres).");
            if (String.IsNullOrWhiteSpace(usuario) || usuario.Trim().Length > 60)
                throw new ArgumentException("El usuario debe tener entre 1 y 60 caracteres.");
            if (String.IsNullOrEmpty(contrasena) || contrasena.Length < 10 || contrasena.Length > 200)
                throw new ArgumentException("La contrasena debe tener entre 10 y 200 caracteres.");
        }

        private static string NormalizarCorreo(string correoElectronico)
        {
            string correo = (correoElectronico ?? String.Empty).Trim().ToLowerInvariant();
            if (correo.Length == 0 || correo.Length > 254)
                throw new ArgumentException("Escribe un correo electronico valido.");

            try
            {
                var direccion = new MailAddress(correo);
                if (!String.Equals(direccion.Address, correo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Escribe un correo electronico valido.");
            }
            catch (FormatException)
            {
                throw new ArgumentException("Escribe un correo electronico valido.");
            }

            return correo;
        }

        /// <summary>Deriva un hash PBKDF2 con una sal nueva para guardar, nunca la clave original.</summary>
        private static string CrearHash(string contrasena)
        {
            byte[] salt = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash;
            using (var derivador = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256))
                hash = derivador.GetBytes(HashBytes);
            return "PBKDF2-SHA256$" + Iteraciones.ToString(CultureInfo.InvariantCulture) + "$" +
                   Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        /// <summary>Compara el hash derivado de la clave ingresada con el hash almacenado.</summary>
        private static bool VerificarContrasena(string contrasena, string almacenada)
        {
            if (String.IsNullOrEmpty(contrasena) || String.IsNullOrEmpty(almacenada)) return false;
            string[] partes = almacenada.Split('$');
            int iteraciones;
            if (partes.Length != 4 || partes[0] != "PBKDF2-SHA256" ||
                !Int32.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out iteraciones) || iteraciones < 10000)
                return false;
            try
            {
                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] hashEsperado = Convert.FromBase64String(partes[3]);
                if (salt.Length < 16 || hashEsperado.Length != HashBytes) return false;
                byte[] calculado;
                using (var derivador = new Rfc2898DeriveBytes(contrasena, salt, iteraciones, HashAlgorithmName.SHA256))
                    calculado = derivador.GetBytes(hashEsperado.Length);
                int diferencia = 0;
                for (int i = 0; i < hashEsperado.Length; i++) diferencia |= hashEsperado[i] ^ calculado[i];
                return diferencia == 0;
            }
            catch (FormatException) { return false; }
        }
    }
}
