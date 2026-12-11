/* Ejecutar una sola vez en LigaArnaldoChacon. Compatible con reejecucion. */
USE [LigaArnaldoChacon];
GO

IF OBJECT_ID(N'dbo.AccesoIntentos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccesoIntentos
    (
        IdentificadorHash CHAR(64) NOT NULL,
        DireccionIP VARCHAR(45) NOT NULL,
        Intentos SMALLINT NOT NULL CONSTRAINT DF_AccesoIntentos_Intentos DEFAULT (0),
        BloqueadoHasta DATETIME2(0) NULL,
        UltimoIntento DATETIME2(0) NOT NULL CONSTRAINT DF_AccesoIntentos_Ultimo DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_AccesoIntentos PRIMARY KEY (IdentificadorHash, DireccionIP)
    );
END
GO

IF OBJECT_ID(N'dbo.RecuperacionesContrasena', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RecuperacionesContrasena
    (
        TokenHash BINARY(32) NOT NULL CONSTRAINT PK_RecuperacionesContrasena PRIMARY KEY,
        UsuarioId INT NOT NULL,
        CreadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_Recuperaciones_Creado DEFAULT (SYSUTCDATETIME()),
        ExpiraEn DATETIME2(0) NOT NULL,
        UsadoEn DATETIME2(0) NULL,
        CONSTRAINT FK_Recuperaciones_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios(UsuarioId)
    );
    CREATE INDEX IX_Recuperaciones_Usuario_Expira
        ON dbo.RecuperacionesContrasena (UsuarioId, ExpiraEn);
END
GO

IF OBJECT_ID(N'dbo.BitacoraAdministrativa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BitacoraAdministrativa
    (
        BitacoraId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BitacoraAdministrativa PRIMARY KEY,
        UsuarioId INT NULL,
        Accion VARCHAR(40) NOT NULL,
        Entidad VARCHAR(40) NOT NULL,
        EntidadId INT NULL,
        Detalle NVARCHAR(500) NULL,
        DireccionIP VARCHAR(45) NULL,
        CreadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_Bitacora_Creado DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_Bitacora_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios(UsuarioId)
    );
    CREATE INDEX IX_Bitacora_Creado ON dbo.BitacoraAdministrativa (CreadoEn DESC);
    CREATE INDEX IX_Bitacora_Usuario ON dbo.BitacoraAdministrativa (UsuarioId, CreadoEn DESC);
END
GO

IF OBJECT_ID(N'dbo.ValoracionesEquipos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ValoracionesEquipos
    (
        ValoracionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ValoracionesEquipos PRIMARY KEY,
        UsuarioId INT NOT NULL,
        EquipoId INT NOT NULL,
        Puntuacion TINYINT NOT NULL,
        CreadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_Valoraciones_Creado DEFAULT (SYSUTCDATETIME()),
        ActualizadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_Valoraciones_Actualizado DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Valoraciones_UsuarioEquipo UNIQUE (UsuarioId, EquipoId),
        CONSTRAINT CK_Valoraciones_Puntuacion CHECK (Puntuacion BETWEEN 1 AND 5),
        CONSTRAINT FK_Valoraciones_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
        CONSTRAINT FK_Valoraciones_Equipos FOREIGN KEY (EquipoId) REFERENCES dbo.Equipos(EquipoId)
    );
    CREATE INDEX IX_Valoraciones_Equipo ON dbo.ValoracionesEquipos (EquipoId, Puntuacion);
END
GO

IF OBJECT_ID(N'dbo.ComentariosEquipos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ComentariosEquipos
    (
        ComentarioId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ComentariosEquipos PRIMARY KEY,
        UsuarioId INT NOT NULL,
        EquipoId INT NOT NULL,
        Comentario NVARCHAR(500) NOT NULL,
        CreadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_ComentariosEquipos_Creado DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_ComentariosEquipos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
        CONSTRAINT FK_ComentariosEquipos_Equipos FOREIGN KEY (EquipoId) REFERENCES dbo.Equipos(EquipoId)
    );
    CREATE INDEX IX_ComentariosEquipos_Equipo ON dbo.ComentariosEquipos (EquipoId, CreadoEn DESC);
END
GO
