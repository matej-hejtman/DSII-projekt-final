CREATE OR ALTER PROCEDURE F_Update_Dukaz(
    @p_evid INT,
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
            SET @p_ret = 2;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Clovek WHERE cid = @p_zodpovedna_osoba)
        BEGIN
            ROLLBACK;
            SET @p_ret = 3;
            RETURN;
        END

        UPDATE Dukaz
        SET
            typ = @p_typ,
            popis = @p_popis,
            datum_ziskani = @p_datum_ziskani,
            misto_ziskani = @p_misto_ziskani,
            zodpovedna_osoba = @p_zodpovedna_osoba,
            stav = @p_stav,
            autor_posledni_aktualizace = @p_autor,
            poznamky = @p_poznamky
        WHERE evid = @p_evid;

        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK;
            SET @p_ret = 0;
            RETURN;
        END

        SET @p_ret = 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @p_ret = 0;
    END CATCH
END;
