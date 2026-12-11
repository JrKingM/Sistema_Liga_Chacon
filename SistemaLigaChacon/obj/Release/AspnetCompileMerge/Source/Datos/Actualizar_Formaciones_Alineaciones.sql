/* Formacion tactica por partido y equipo participante. Ejecutar una vez en la BD de la liga. */
IF OBJECT_ID(N'dbo.PartidoFormaciones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PartidoFormaciones
    (
        PartidoFormacionId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PartidoFormaciones PRIMARY KEY,
        PartidoId INT NOT NULL,
        InscripcionEquipoId INT NOT NULL,
        Formacion VARCHAR(20) NOT NULL
            CONSTRAINT DF_PartidoFormaciones_Formacion DEFAULT ('4-4-2'),
        ActualizadoEn DATETIME2(0) NOT NULL
            CONSTRAINT DF_PartidoFormaciones_Actualizado DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PartidoFormaciones_PartidoEquipo
            UNIQUE (PartidoId, InscripcionEquipoId),
        CONSTRAINT FK_PartidoFormaciones_Partidos
            FOREIGN KEY (PartidoId) REFERENCES dbo.Partidos(PartidoId),
        CONSTRAINT FK_PartidoFormaciones_Equipos
            FOREIGN KEY (InscripcionEquipoId) REFERENCES dbo.EquipoInscripciones(InscripcionEquipoId)
    );
END
GO
