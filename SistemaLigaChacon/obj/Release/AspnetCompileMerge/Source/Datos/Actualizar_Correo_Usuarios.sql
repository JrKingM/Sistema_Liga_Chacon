/*
    Ejecutar una vez en SQL Server Management Studio sobre la base existente.
    Agrega correo unico a Usuarios sin modificar las cuentas actuales.
*/
USE [LigaArnaldoChacon];
GO

IF COL_LENGTH(N'dbo.Usuarios', N'CorreoElectronico') IS NULL
    ALTER TABLE dbo.Usuarios ADD CorreoElectronico NVARCHAR(254) NULL;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Usuarios')
      AND name = N'UX_Usuarios_CorreoElectronico')
BEGIN
    CREATE UNIQUE INDEX UX_Usuarios_CorreoElectronico
        ON dbo.Usuarios (CorreoElectronico)
        WHERE CorreoElectronico IS NOT NULL;
END
GO
