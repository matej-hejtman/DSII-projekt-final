CREATE OR ALTER PROCEDURE F_Insert_Dukaz(
    @p_typ VARCHAR(255),
    @p_popis TEXT,
    @p_datum_ziskani DATE,
    @p_misto_ziskani VARCHAR(255),
    @p_zodpovedna_osoba INT,
    @p_stav VARCHAR(255),
    @p_autor VARCHAR(255),
    @p_poznamky TEXT,
    @p_ret INT OUT 
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Adresa WHERE adresa = @p_misto_ziskani)
        BEGIN
            ROLLBACK;
            SET @p_ret = -2;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Clovek WHERE cid = @p_zodpovedna_osoba)
        BEGIN
            ROLLBACK;
            SET @p_ret = -3;
            RETURN;
        END

        INSERT INTO Dukaz (
            typ, popis, datum_ziskani, misto_ziskani, zodpovedna_osoba, stav,
            datum_registrace, autor_posledni_aktualizace, poznamky
        )
        VALUES (
            @p_typ, @p_popis, @p_datum_ziskani, @p_misto_ziskani, @p_zodpovedna_osoba, @p_stav,
            GETDATE(), @p_autor, @p_poznamky
        );

        SET @p_ret = SCOPE_IDENTITY();
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @p_ret = 0;
    END CATCH
END;
