CREATE OR ALTER PROCEDURE F_Update_Dusledek(
    @p_cons_id INT,
    @p_nazev VARCHAR(63),
    @p_typ VARCHAR(63),
    @p_delka INT,
    @p_podminky TEXT,
    @p_popis TEXT,
    @p_autor VARCHAR(255),
    @p_poznamky TEXT,
    @p_ret INT OUT
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY
        UPDATE Dusledek
        SET
            nazev = @p_nazev,
            typ = @p_typ,
            delka = @p_delka,
            podminky = @p_podminky,
            popis = @p_popis,
            autor_posledni_aktualizace = @p_autor,
            poznamky = @p_poznamky
        WHERE cons_id = @p_cons_id;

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
