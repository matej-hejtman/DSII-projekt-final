CREATE OR ALTER PROCEDURE F_Update_Osoba(
    @p_cid INT,
    @p_jmeno VARCHAR(255),
    @p_prijmeni VARCHAR(31),
    @p_adresa_trvala VARCHAR(255),
    @p_adresa_aktualni VARCHAR(255),
    @p_vyska INT,
    @p_vaha INT,
    @p_barva_oci VARCHAR(31),
    @p_barva_vlasu VARCHAR(31),
    @p_zvlastni_znaky TEXT,
    @p_rizikovy_level INT,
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
            SET @p_ret = 2;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM Adresa WHERE adresa = @p_adresa_aktualni)
        BEGIN
            ROLLBACK;
            SET @p_ret = 3;
            RETURN;
        END

        UPDATE Clovek
        SET
            jmeno = @p_jmeno,
            prijmeni = @p_prijmeni,
            adresa_trvala = @p_adresa_trvala,
            adresa_aktualni = @p_adresa_aktualni,
            vyska = @p_vyska,
            vaha = @p_vaha,
            barva_oci = @p_barva_oci,
            barva_vlasu = @p_barva_vlasu,
            zvlastni_znaky = @p_zvlastni_znaky,
            rizikovy_level = @p_rizikovy_level,
            autor_posledni_aktualizace = @p_autor,
            poznamky = @p_poznamky
        WHERE cid = @p_cid;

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
