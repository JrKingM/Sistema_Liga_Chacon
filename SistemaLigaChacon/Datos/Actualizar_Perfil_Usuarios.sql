/* Agrega el campo de foto de perfil a bases de datos ya creadas. */
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
    THROW 50030, 'No existe la tabla dbo.Usuarios.', 1;
GO

IF COL_LENGTH(N'dbo.Usuarios', N'AvatarUrl') IS NULL
    ALTER TABLE dbo.Usuarios ADD AvatarUrl NVARCHAR(260) NULL;
GO
