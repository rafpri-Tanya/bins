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
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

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
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AuditEvents] (
    [Id] uniqueidentifier NOT NULL,
    [EntityType] nvarchar(max) NOT NULL,
    [EntityId] nvarchar(max) NOT NULL,
    [EventType] nvarchar(max) NOT NULL,
    [UserId] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [DetailsJson] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AuditEvents] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Scans] (
    [Id] uniqueidentifier NOT NULL,
    [StoreId] int NULL,
    [WorkerUserId] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [ProcessingMs] int NULL,
    [BarcodeValue] nvarchar(max) NULL,
    [OcrText] nvarchar(max) NULL,
    [ConfidenceTop] float NULL,
    CONSTRAINT [PK_Scans] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [SelectedMatches] (
    [Id] uniqueidentifier NOT NULL,
    [ScanId] uniqueidentifier NOT NULL,
    [CandidateId] uniqueidentifier NULL,
    [SelectedAt] datetime2 NOT NULL,
    [SelectedByUserId] nvarchar(max) NOT NULL,
    [NotFound] bit NOT NULL,
    CONSTRAINT [PK_SelectedMatches] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Stores] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Enabled] bit NOT NULL,
    CONSTRAINT [PK_Stores] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Candidates] (
    [Id] uniqueidentifier NOT NULL,
    [ScanId] uniqueidentifier NOT NULL,
    [Rank] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Brand] nvarchar(max) NULL,
    [Model] nvarchar(max) NULL,
    [Confidence] float NOT NULL,
    [ReasonCodesJson] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Candidates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Candidates_Scans_ScanId] FOREIGN KEY ([ScanId]) REFERENCES [Scans] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ScanImages] (
    [Id] uniqueidentifier NOT NULL,
    [ScanId] uniqueidentifier NOT NULL,
    [FilePath] nvarchar(max) NOT NULL,
    [Kind] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ScanImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ScanImages_Scans_ScanId] FOREIGN KEY ([ScanId]) REFERENCES [Scans] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [SellerListings] (
    [Id] uniqueidentifier NOT NULL,
    [CandidateId] uniqueidentifier NOT NULL,
    [Seller] nvarchar(450) NOT NULL,
    [Price] decimal(12,2) NOT NULL,
    [Currency] nvarchar(max) NOT NULL,
    [Url] nvarchar(max) NOT NULL,
    [Condition] nvarchar(max) NULL,
    [Shipping] decimal(12,2) NULL,
    [LastCheckedAt] datetime2 NOT NULL,
    [RawJson] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SellerListings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SellerListings_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_Candidates_ScanId_Rank] ON [Candidates] ([ScanId], [Rank]);
GO

CREATE INDEX [IX_ScanImages_ScanId] ON [ScanImages] ([ScanId]);
GO

CREATE INDEX [IX_Scans_CreatedAt_StoreId] ON [Scans] ([CreatedAt], [StoreId]);
GO

CREATE INDEX [IX_SellerListings_CandidateId] ON [SellerListings] ([CandidateId]);
GO

CREATE INDEX [IX_SellerListings_Seller_LastCheckedAt] ON [SellerListings] ([Seller], [LastCheckedAt]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260223191706_InitialCreate', N'8.0.8');
GO

COMMIT;
GO

