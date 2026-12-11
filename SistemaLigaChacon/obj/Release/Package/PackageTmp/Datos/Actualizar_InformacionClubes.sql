/*
    Agrega fichas publicas de equipos a una base ya creada.
    No incluye DNI ni telefonos personales tomados de las fichas fotografiadas.
*/
USE [LigaArnaldoChacon];
GO

IF OBJECT_ID(N'dbo.EquipoDatosPublicos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EquipoDatosPublicos
    (
        Codigo VARCHAR(10) NOT NULL CONSTRAINT PK_EquipoDatosPublicos PRIMARY KEY,
        FechaFundacion NVARCHAR(80) NULL,
        DelegadoPropietario NVARCHAR(120) NULL,
        DelegadoSuplente NVARCHAR(120) NULL,
        ColoresUniforme NVARCHAR(200) NULL,
        Presidente NVARCHAR(120) NULL,
        DirectorTecnico NVARCHAR(120) NULL,
        ActualizadoEn DATETIME2(0) NOT NULL CONSTRAINT DF_EquipoDatosPublicos_Actualizado DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_EquipoDatosPublicos_Equipos FOREIGN KEY (Codigo) REFERENCES dbo.Equipos(Codigo)
    );
END
GO

MERGE dbo.EquipoDatosPublicos AS destino
USING (VALUES
    ('RDY', N'26 de febrero de 1993', N'Roberto Diaz', N'Jose Alfredo Marquez', NULL, N'Ramon de Jesus Aviles Cordova', NULL),
    ('RG', N'28 de noviembre de 1984', N'Simon Alonso Castellanos Quintanilla', N'Miguel Angel Pena Castellanos', N'Azul', N'Simon Alonso Castellanos Quintanilla', NULL),
    ('FCR', N'20 de julio de 2023', N'Miguel Madrid', N'Wilmer Edgardo Mayorga', N'Azul y blanco', N'Miguel Madrid', NULL),
    ('MFC', N'7 de marzo de 2021', N'Jose Luis Alvarado', N'Denia Maribel Pacheco', N'Rojo vino y azul / blanco, rojo y negro', N'Jose Luis Alvarado', NULL),
    ('ASC', N'1 de febrero de 2001', N'Mario Roberto Perdomo Palacios', N'Alvaro Rene Zepeda Redondo', N'Rojo vino, azul marino y negro', N'Mario Roberto Perdomo Palacios', NULL),
    ('PSGC', N'14 de julio de 2020', N'Elmer Geovany Bueso Rodriguez', N'Cristian J. Mendieta', N'Negro', N'Cristian Jonas Mendieta', NULL),
    ('ASA', N'19 de junio de 2009', N'Jose Humberto Redondo Ulloa', N'Norma Lizeth Discua Andres', N'Naranja con negro / azul con negro', N'Ingrid Loany Redondo Sanchez', N'Jose Humberto Redondo Ulloa'),
    ('CDI', N'20 de julio de 1989', N'Donald David Buezo Orellana', N'Juan David Zuniga', N'Rosa y negro', N'Victor Manuel Torres', NULL),
    ('CDEC', N'Junio de 2023', N'Carolbin Rolando Orellana', N'Melvin Miguel Vijal', N'Verde', N'Felix Garcia', NULL),
    ('SPFC', N'Marzo de 2015', N'Adriel Fernando Sanchez', N'Ipolito Castillo', N'Rojo y negro', N'Adriel Fernando Sanchez', NULL)
) AS origen (Codigo, FechaFundacion, DelegadoPropietario, DelegadoSuplente, ColoresUniforme, Presidente, DirectorTecnico)
ON destino.Codigo = origen.Codigo
WHEN MATCHED THEN UPDATE SET
    destino.FechaFundacion = origen.FechaFundacion,
    destino.DelegadoPropietario = origen.DelegadoPropietario,
    destino.DelegadoSuplente = origen.DelegadoSuplente,
    destino.ColoresUniforme = origen.ColoresUniforme,
    destino.Presidente = origen.Presidente,
    destino.DirectorTecnico = origen.DirectorTecnico,
    destino.ActualizadoEn = SYSUTCDATETIME()
WHEN NOT MATCHED BY TARGET AND EXISTS (SELECT 1 FROM dbo.Equipos e WHERE e.Codigo = origen.Codigo)
THEN INSERT (Codigo, FechaFundacion, DelegadoPropietario, DelegadoSuplente, ColoresUniforme, Presidente, DirectorTecnico)
     VALUES (origen.Codigo, origen.FechaFundacion, origen.DelegadoPropietario, origen.DelegadoSuplente, origen.ColoresUniforme, origen.Presidente, origen.DirectorTecnico);
GO
