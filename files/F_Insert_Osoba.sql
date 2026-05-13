CREATE OR ALTER PROCEDURE F_Insert_Osoba(
    @p_rodne_cislo VARCHAR(255),
    @p_jmeno VARCHAR(255),
    @p_prijmeni VARCHAR(255),
    @p_datum_narozeni DATE,
    @p_misto_narozeni VARCHAR(255),
    @p_statni_obcanstvi VARCHAR(255),
    @p_adresa_trvala VARCHAR(255),
    @p_adresa_aktualni VARCHAR(255),
    @p_pohlavi CHAR(1),
    @p_barva_oci VARCHAR(255),
    @p_barva_vlasu VARCHAR(255),
    @p_vyska INT,
    @p_vaha INT,
    @p_autor VARCHAR(255),
    @p_poznamky TEXT,
    @p_ret INT OUT
)
AS
BEGIN
    SET @p_ret = 0;

    BEGIN TRANSACTION;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Adresa WHERE adresa = @p_adresa_trvala)
        BEGIN
            ROLLBACK;
            SET @p_ret = -2;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Adresa WHERE adresa = @p_adresa_aktualni)
        BEGIN
            ROLLBACK;
            SET @p_ret = -3;
            RETURN;
        END

        INSERT INTO Clovek (
            rodne_cislo, jmeno, prijmeni, datum_narozeni, misto_narozeni, 
            statni_obcanstvi, adresa_trvala, adresa_aktualni, pohlavi, 
            barva_oci, barva_vlasu, vyska, vaha, 
            datum_registrace, autor_posledni_aktualizace, poznamky
        )
        VALUES (
            @p_rodne_cislo, @p_jmeno, @p_prijmeni, @p_datum_narozeni, @p_misto_narozeni,
            @p_statni_obcanstvi, @p_adresa_trvala, @p_adresa_aktualni, @p_pohlavi,
            @p_barva_oci, @p_barva_vlasu, @p_vyska, @p_vaha,
            GETDATE(), @p_autor, @p_poznamky
        );

        SET @p_ret = SCOPE_IDENTITY();
        
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;
        SET @p_ret = 0;
    END CATCH
END;