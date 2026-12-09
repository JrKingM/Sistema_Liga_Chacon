/*
    Completa el catalogo de tipos de evento en una base SmarterASP existente.
    Conserva dbo.EventosPartido.Tipo por compatibilidad con instalaciones antiguas.
    La transaccion evita dejar una migracion parcial si hay tipos no reconocidos.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.TiposEvento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposEvento
    (
        TipoEventoId SMALLINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TiposEvento PRIMARY KEY,
        Codigo VARCHAR(20) NOT NULL,
        Nombre NVARCHAR(50) NOT NULL,
        EsSancion BIT NOT NULL CONSTRAINT DF_TiposEvento_EsSancion DEFAULT (0),
        Activo BIT NOT NULL CONSTRAINT DF_TiposEvento_Activo DEFAULT (1),
        CONSTRAINT UQ_TiposEvento_Codigo UNIQUE (Codigo)
    );
END
GO

MERGE dbo.TiposEvento AS destino
USING (VALUES
    ('GOL', N'Gol', 0),
    ('AUTOGOL', N'Autogol', 0),
    ('FALTA', N'Falta', 0),
    ('AMARILLA', N'Tarjeta amarilla', 1),
    ('ROJA', N'Tarjeta roja', 1),
    ('LESION', N'Lesion', 0)
) AS origen(Codigo, Nombre, EsSancion)
ON destino.Codigo = origen.Codigo
WHEN MATCHED THEN UPDATE SET Nombre = origen.Nombre, EsSancion = origen.EsSancion
WHEN NOT MATCHED THEN INSERT (Codigo, Nombre, EsSancion)
    VALUES (origen.Codigo, origen.Nombre, origen.EsSancion);
GO

IF COL_LENGTH(N'dbo.EventosPartido', N'TipoEventoId') IS NULL
    ALTER TABLE dbo.EventosPartido ADD TipoEventoId SMALLINT NULL;
GO

IF COL_LENGTH(N'dbo.EventosPartido', N'Tipo') IS NOT NULL
BEGIN
    EXEC(N'UPDATE ep
          SET TipoEventoId = te.TipoEventoId
          FROM dbo.EventosPartido ep
          INNER JOIN dbo.TiposEvento te ON te.Codigo = ep.Tipo
          WHERE ep.TipoEventoId IS NULL;');
END
GO

IF EXISTS (SELECT 1 FROM dbo.EventosPartido WHERE TipoEventoId IS NULL)
    THROW 50020, 'Hay eventos con un tipo no reconocido en dbo.TiposEvento; revisa esos registros antes de continuar.', 1;
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.EventosPartido')
      AND name = N'TipoEventoId'
      AND is_nullable = 1)
    ALTER TABLE dbo.EventosPartido ALTER COLUMN TipoEventoId SMALLINT NOT NULL;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE parent_object_id = OBJECT_ID(N'dbo.EventosPartido')
      AND name = N'FK_EventosPartido_TiposEvento')
    ALTER TABLE dbo.EventosPartido ADD CONSTRAINT FK_EventosPartido_TiposEvento
        FOREIGN KEY (TipoEventoId) REFERENCES dbo.TiposEvento(TipoEventoId);
GO

COMMIT TRANSACTION;
