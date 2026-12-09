namespace SistemaLigaChacon.Logica
{
    public sealed class CuentaUsuario
    {
        public int UsuarioId { get; set; }
        public string NombreMostrar { get; set; }
        public string Rol { get; set; }
        public int EquipoId { get; set; }
        public string CorreoElectronico { get; set; }
    }
}
