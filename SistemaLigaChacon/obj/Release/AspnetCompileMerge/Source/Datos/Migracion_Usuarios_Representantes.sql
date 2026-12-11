/*
  Ejecutar una vez en db_ad1f75_ligachacondb después de respaldar la base.
  Agrega el rol REPRESENTANTE y su relación obligatoria con un equipo.
*/
IF COL_LENGTH(N'dbo.Usuarios', N'EquipoId') IS NULL
    ALTER TABLE dbo.Usuarios ADD EquipoId INT NULL;
GO

IF COL_LENGTH(N'dbo.Usuarios', N'Rol') < 25
    ALTER TABLE dbo.Usuarios ALTER COLUMN Rol VARCHAR(25) NOT NULL;
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Usuarios') AND name=N'CK_Usuarios_Rol')
    ALTER TABLE dbo.Usuarios DROP CONSTRAINT CK_Usuarios_Rol;
GO

ALTER TABLE dbo.Usuarios ADD CONSTRAINT CK_Usuarios_Rol
CHECK ((Rol IN ('SUPERADMINISTRADOR','ADMINISTRADOR','USUARIO') AND EquipoId IS NULL)
    OR (Rol='REPRESENTANTE' AND EquipoId IS NOT NULL));
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_Usuarios_Equipos')
    ALTER TABLE dbo.Usuarios ADD CONSTRAINT FK_Usuarios_Equipos
    FOREIGN KEY (EquipoId) REFERENCES dbo.Equipos(EquipoId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios') AND name=N'UX_Usuarios_RolUnico')
    CREATE UNIQUE INDEX UX_Usuarios_RolUnico ON dbo.Usuarios(Rol)
    WHERE Rol IN ('SUPERADMINISTRADOR','ADMINISTRADOR');
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios') AND name=N'UX_Usuarios_RepresentanteActivoEquipo')
    CREATE UNIQUE INDEX UX_Usuarios_RepresentanteActivoEquipo ON dbo.Usuarios(EquipoId)
    WHERE Rol='REPRESENTANTE' AND Activo=1;
GO

IF OBJECT_ID(N'dbo.CodigosAccesoAdministrativo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CodigosAccesoAdministrativo
    (
        CodigoId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CodigosAccesoAdministrativo PRIMARY KEY,
        UsuarioId INT NOT NULL,
        CodigoHash BINARY(32) NOT NULL,
        ExpiraEn DATETIME2(0) NOT NULL,
        UsadoEn DATETIME2(0) NULL,
        CreadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_CodigosAccesoAdministrativo_CreadoEn DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT FK_CodigosAccesoAdministrativo_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId) ON DELETE CASCADE
    );
    CREATE INDEX IX_CodigosAccesoAdministrativo_Usuario ON dbo.CodigosAccesoAdministrativo(UsuarioId, ExpiraEn);
END;
GO
