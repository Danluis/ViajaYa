IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Aerolineas] (
        [AerolineaId] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Pais] nvarchar(60) NOT NULL,
        CONSTRAINT [PK_Aerolineas] PRIMARY KEY ([AerolineaId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Agentes] (
        [AgenteId] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Codigo] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Agentes] PRIMARY KEY ([AgenteId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(256) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Destinos] (
        [DestinoId] int NOT NULL IDENTITY,
        [Ciudad] nvarchar(80) NOT NULL,
        [Pais] nvarchar(60) NOT NULL,
        [Descripcion] nvarchar(300) NULL,
        CONSTRAINT [PK_Destinos] PRIMARY KEY ([DestinoId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUserPasskeys] (
        [CredentialId] varbinary(1024) NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [Data] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AspNetUserPasskeys] PRIMARY KEY ([CredentialId]),
        CONSTRAINT [FK_AspNetUserPasskeys_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Clientes] (
        [ClienteId] int NOT NULL IDENTITY,
        [Cedula] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(100) NOT NULL,
        [Telefono] nvarchar(20) NOT NULL,
        [Email] nvarchar(100) NOT NULL,
        [ApplicationUserId] nvarchar(450) NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([ClienteId]),
        CONSTRAINT [FK_Clientes_AspNetUsers_ApplicationUserId] FOREIGN KEY ([ApplicationUserId]) REFERENCES [AspNetUsers] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Hoteles] (
        [HotelId] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Direccion] nvarchar(150) NOT NULL,
        [Categoria] int NOT NULL,
        [DestinoId] int NOT NULL,
        [HabitacionesDisponibles] int NOT NULL,
        [PrecioPorNoche] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Hoteles] PRIMARY KEY ([HotelId]),
        CONSTRAINT [FK_Hoteles_Destinos_DestinoId] FOREIGN KEY ([DestinoId]) REFERENCES [Destinos] ([DestinoId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [Vuelos] (
        [VueloId] int NOT NULL IDENTITY,
        [NumeroVuelo] nvarchar(20) NOT NULL,
        [AerolineaId] int NOT NULL,
        [DestinoId] int NOT NULL,
        [FechaSalida] datetime2 NOT NULL,
        [FechaLlegada] datetime2 NOT NULL,
        [AsientosDisponibles] int NOT NULL,
        [Precio] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Vuelos] PRIMARY KEY ([VueloId]),
        CONSTRAINT [FK_Vuelos_Aerolineas_AerolineaId] FOREIGN KEY ([AerolineaId]) REFERENCES [Aerolineas] ([AerolineaId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Vuelos_Destinos_DestinoId] FOREIGN KEY ([DestinoId]) REFERENCES [Destinos] ([DestinoId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [ReservaHoteles] (
        [ReservaHotelId] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [AgenteId] int NULL,
        [FechaReserva] datetime2 NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_ReservaHoteles] PRIMARY KEY ([ReservaHotelId]),
        CONSTRAINT [FK_ReservaHoteles_Agentes_AgenteId] FOREIGN KEY ([AgenteId]) REFERENCES [Agentes] ([AgenteId]),
        CONSTRAINT [FK_ReservaHoteles_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([ClienteId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [ReservaVuelos] (
        [ReservaVueloId] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [AgenteId] int NULL,
        [FechaReserva] datetime2 NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_ReservaVuelos] PRIMARY KEY ([ReservaVueloId]),
        CONSTRAINT [FK_ReservaVuelos_Agentes_AgenteId] FOREIGN KEY ([AgenteId]) REFERENCES [Agentes] ([AgenteId]),
        CONSTRAINT [FK_ReservaVuelos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([ClienteId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [DetalleReservaHoteles] (
        [DetalleId] int NOT NULL IDENTITY,
        [ReservaHotelId] int NOT NULL,
        [HotelId] int NOT NULL,
        [CantidadHabitaciones] int NOT NULL,
        [CantidadNoches] int NOT NULL,
        [PrecioUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_DetalleReservaHoteles] PRIMARY KEY ([DetalleId]),
        CONSTRAINT [FK_DetalleReservaHoteles_Hoteles_HotelId] FOREIGN KEY ([HotelId]) REFERENCES [Hoteles] ([HotelId]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetalleReservaHoteles_ReservaHoteles_ReservaHotelId] FOREIGN KEY ([ReservaHotelId]) REFERENCES [ReservaHoteles] ([ReservaHotelId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE TABLE [DetalleReservaVuelos] (
        [DetalleId] int NOT NULL IDENTITY,
        [ReservaVueloId] int NOT NULL,
        [VueloId] int NOT NULL,
        [CantidadAsientos] int NOT NULL,
        [PrecioUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_DetalleReservaVuelos] PRIMARY KEY ([DetalleId]),
        CONSTRAINT [FK_DetalleReservaVuelos_ReservaVuelos_ReservaVueloId] FOREIGN KEY ([ReservaVueloId]) REFERENCES [ReservaVuelos] ([ReservaVueloId]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetalleReservaVuelos_Vuelos_VueloId] FOREIGN KEY ([VueloId]) REFERENCES [Vuelos] ([VueloId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_AspNetUserPasskeys_UserId] ON [AspNetUserPasskeys] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_Clientes_ApplicationUserId] ON [Clientes] ([ApplicationUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_DetalleReservaHoteles_HotelId] ON [DetalleReservaHoteles] ([HotelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_DetalleReservaHoteles_ReservaHotelId] ON [DetalleReservaHoteles] ([ReservaHotelId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_DetalleReservaVuelos_ReservaVueloId] ON [DetalleReservaVuelos] ([ReservaVueloId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_DetalleReservaVuelos_VueloId] ON [DetalleReservaVuelos] ([VueloId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_Hoteles_DestinoId] ON [Hoteles] ([DestinoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_ReservaHoteles_AgenteId] ON [ReservaHoteles] ([AgenteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_ReservaHoteles_ClienteId] ON [ReservaHoteles] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_ReservaVuelos_AgenteId] ON [ReservaVuelos] ([AgenteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_ReservaVuelos_ClienteId] ON [ReservaVuelos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_Vuelos_AerolineaId] ON [Vuelos] ([AerolineaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    CREATE INDEX [IX_Vuelos_DestinoId] ON [Vuelos] ([DestinoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204125529_InitialCreateSqlServer'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204125529_InitialCreateSqlServer', N'11.0.0');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204221007_ConfigurarPrecisionDecimales'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204221007_ConfigurarPrecisionDecimales', N'11.0.0');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
    FROM [sys].[columns] [c]
    WHERE [c].[object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Telefono';
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [Clientes] ALTER COLUMN [Telefono] nvarchar(10) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
    FROM [sys].[columns] [c]
    WHERE [c].[object_id] = OBJECT_ID(N'[Clientes]') AND [c].[name] = N'Cedula';
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Clientes] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Clientes] ALTER COLUMN [Cedula] nvarchar(11) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Hoteles_Nombre_DestinoId] ON [Hoteles] ([Nombre], [DestinoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Cedula] ON [Clientes] ([Cedula]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Email] ON [Clientes] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Telefono] ON [Clientes] ([Telefono]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Agentes_Codigo] ON [Agentes] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261206144538_ValidacionesUnicas'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261206144538_ValidacionesUnicas', N'11.0.0');
END;

COMMIT;
GO

