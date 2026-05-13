CREATE OR ALTER PROCEDURE F_Insert_Zlocin(
    @p_nazev VARCHAR(255),
    @p_typ VARCHAR(255),
    @p_zavaznost INT,
    @p_datum_zlocinu DATE,
    @p_popis TEXT,
    @p_trestni_stupen VARCHAR(31),
    @p_misto_zlocinu VARCHAR(255),
    @p_autor VARCHAR(255),
    @p_ret INT OUT
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY

        IF NOT EXISTS (SELECT 1 FROM Adresa WHERE adresa = @p_misto_zlocinu)
        BEGIN
            ROLLBACK;
            SET @p_ret = -2;
            RETURN;
        END

        INSERT INTO Zlocin (
            zavaznost, nazev, typ, popis, datum_zlocinu,
            misto_zlocinu, trestni_stupen, autor_posledni_aktualizace
        )
        VALUES (
            @p_zavaznost, @p_nazev, @p_typ, @p_popis, @p_datum_zlocinu,
            @p_misto_zlocinu, @p_trestni_stupen, @p_autor
        );

        SET @p_ret = SCOPE_IDENTITY();
        COMMIT;

    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @p_ret = 0;
    END CATCH
END;
