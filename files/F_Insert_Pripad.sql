CREATE OR ALTER PROCEDURE F_Insert_Pripad(
    @p_cislo_pripadu VARCHAR(10),
    @p_datum_zahajeni DATE,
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

        IF EXISTS (SELECT 1 FROM Pripad WHERE cislo_pripadu = @p_cislo_pripadu)
        BEGIN
            ROLLBACK;
            SET @p_ret = -4;
            RETURN;
        END

        INSERT INTO Pripad (
            cislo_pripadu, datum_zahajeni, stav, priorita,
            typ_pripadu, popis, vedouci_pripad, autor_posledni_aktualizace
        )
        VALUES (
            @p_cislo_pripadu, @p_datum_zahajeni, @p_stav, @p_priorita,
            @p_typ_pripadu, @p_popis, @p_vedouci_pripad, @p_autor
        );

        SET @p_ret = SCOPE_IDENTITY();

        COMMIT;

    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @p_ret = 0;
    END CATCH
END;
