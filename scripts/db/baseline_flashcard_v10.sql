/*
Baseline script to align existing DB (already with core tables) to EF migration v10 (adds Title, SubjectsId to FlashCard)
Run this ONLY if:
 - Table FlashCard exists
 - Columns Title and SubjectsId DO NOT exist yet
 - __EFMigrationsHistory either empty or missing initial/v9 records
Adjust names if your migration IDs differ.
*/

SET XACT_ABORT ON;
GO
BEGIN TRY
    BEGIN TRANSACTION;

    /* Ensure migrations history table exists */
    IF OBJECT_ID(N'__EFMigrationsHistory') IS NULL
    BEGIN
        CREATE TABLE [__EFMigrationsHistory] (
            [MigrationId] NVARCHAR(150) NOT NULL PRIMARY KEY,
            [ProductVersion] NVARCHAR(32) NOT NULL
        );
    END;

    /* Baseline existing earlier migrations (initial + v9) if missing */
    IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20250731174441_initial')
        INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250731174441_initial','9.0.0');

    IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20250810222145_v9')
        INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250810222145_v9','9.0.0');

    /* Add Title / SubjectsId columns if missing */
    IF COL_LENGTH('FlashCard','Title') IS NULL
        ALTER TABLE FlashCard ADD Title NVARCHAR(MAX) NULL;

    IF COL_LENGTH('FlashCard','SubjectsId') IS NULL
        ALTER TABLE FlashCard ADD SubjectsId UNIQUEIDENTIFIER NULL;

    /* Create index + FK only if just added SubjectsId (avoid duplicate errors) */
    IF COL_LENGTH('FlashCard','SubjectsId') IS NOT NULL
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes i
            WHERE i.name = 'IX_FlashCard_SubjectsId' AND i.object_id = OBJECT_ID('FlashCard'))
        BEGIN
            CREATE INDEX IX_FlashCard_SubjectsId ON FlashCard(SubjectsId);
        END;

        IF NOT EXISTS (
            SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_FlashCard_Subjects_SubjectsId')
        BEGIN
            ALTER TABLE FlashCard
            ADD CONSTRAINT FK_FlashCard_Subjects_SubjectsId FOREIGN KEY (SubjectsId)
                REFERENCES Subjects(Id);
        END;
    END;

    /* Register migration v10 if not registered */
    IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20250811215827_v10-flashcards-title-subjects')
        INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('20250811215827_v10-flashcards-title-subjects','9.0.0');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR('[baseline_flashcard_v10] Failed: %s',16,1,@msg);
END CATCH;
GO

/* Verification query */
SELECT TOP 5 Title, SubjectsId FROM FlashCard;
SELECT * FROM __EFMigrationsHistory ORDER BY MigrationId;
