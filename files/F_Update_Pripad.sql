CREATE OR ALTER PROCEDURE F_Update_Pripad(
    @p_pid INT,
    @p_cislo_pripadu VARCHAR(10),
    @p_stav VARCHAR(255),
    @p_priorita INT,
    @p_typ_pripadu VARCHAR(255),
    @p_popis TEXT,
    @p_vedouci_pripad VARCHAR(255),
    @p_autor VARCHAR(255),
    @p_ret INT OUT
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY
        UPDATE Pripad
        SET
            cislo_pripadu = @p_cislo_pripadu,
            stav = @p_stav,
            priorita = @p_priorita,
            typ_pripadu = @p_typ_pripadu,
            popis = @p_popis,
            vedouci_pripad = @p_vedouci_pripad,
            autor_posledni_aktualizace = @p_autor
        WHERE pid = @p_pid;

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
