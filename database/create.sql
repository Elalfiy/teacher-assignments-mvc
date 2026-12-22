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
CREATE TABLE [subjects] (
    [SubjectID] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Grade] int NOT NULL,
    [Duration] float NOT NULL,
    CONSTRAINT [PK_subjects] PRIMARY KEY ([SubjectID])
);

CREATE TABLE [teacher] (
    [TeacherID] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Specialization] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_teacher] PRIMARY KEY ([TeacherID])
);

CREATE TABLE [assignment] (
    [AssignmentID] int NOT NULL IDENTITY,
    [TeacherID] int NOT NULL,
    [SubjectID] int NOT NULL,
    [AssignedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_assignment] PRIMARY KEY ([AssignmentID]),
    CONSTRAINT [FK_assignment_subjects_SubjectID] FOREIGN KEY ([SubjectID]) REFERENCES [subjects] ([SubjectID]) ON DELETE CASCADE,
    CONSTRAINT [FK_assignment_teacher_TeacherID] FOREIGN KEY ([TeacherID]) REFERENCES [teacher] ([TeacherID]) ON DELETE CASCADE
);

CREATE INDEX [IX_assignment_SubjectID] ON [assignment] ([SubjectID]);

CREATE INDEX [IX_assignment_TeacherID] ON [assignment] ([TeacherID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241230015419_init', N'9.0.0');

COMMIT;
GO

