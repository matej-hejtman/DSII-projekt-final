CREATE OR ALTER PROCEDURE F_Update_Zlocin(
    @p_zid  INT,
    @p_nazev VARCHAR(255),
    @p_typ VARCHAR(255),
    @p_zavaznost INT,
    @p_datum_zlocinu DATE,
    @p_popis TEXT,
    @p_trestni_stupen VARCHAR(31),
    @p_misto_zlocinu VARCHAR(255),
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
            SET @p_ret = 2;
            RETURN;
        END

        UPDATE Zlocin
        SET
            nazev = @p_nazev,
            typ = @p_typ,
            zavaznost = @p_zavaznost,
            datum_zlocinu = @p_datum_zlocinu,
            popis = @p_popis,
            trestni_stupen = @p_trestni_stupen,
            misto_zlocinu = @p_misto_zlocinu
        WHERE zid = @p_zid;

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
