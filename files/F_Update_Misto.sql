CREATE OR ALTER PROCEDURE F_Update_Misto(
    @p_adresa VARCHAR(255),
    @p_ulice VARCHAR(255),
    @p_cislo_popisne VARCHAR(20),
    @p_mesto VARCHAR(255),
    @p_psc VARCHAR(20),
    @p_stat VARCHAR(255),
    @p_ret INT OUT
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY
        UPDATE Adresa
        SET
            ulice = @p_ulice,
            cislo_popisne = @p_cislo_popisne,
            mesto = @p_mesto,
            psc = @p_psc,
            stat = @p_stat
        WHERE adresa = @p_adresa;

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
