DELETE FROM Dusledek_Pripad;
DELETE FROM Pripad_Dukaz;
DELETE FROM Pripad_Zlocin;
DELETE FROM Clovek_Pripad;
DELETE FROM Dukaz;
DELETE FROM Zlocin;
DELETE FROM Pripad;
DELETE FROM Clovek;
DELETE FROM Dusledek;
DELETE FROM Role;
DELETE FROM Adresa;

INSERT INTO Adresa (adresa, ulice, cislo_popisne, mesto, psc, stat) VALUES
('Nerudova 456, 118 00 Praha 1', 'Nerudova', '456', 'Praha', '118 00', 'Česká republika'),
('Václavské náměstí 123, 110 00 Praha 1', 'Václavské náměstí', '123', 'Praha', '110 00', 'Česká republika'),
('Dlouhá 789, 130 00 Praha 3', 'Dlouhá', '789', 'Praha', '130 00', 'Česká republika'),
('Pobřežní 100, 186 00 Praha 8', 'Pobřežní', '100', 'Praha', '186 00', 'Česká republika'),
('Wenceslas Square 200, 110 00 Praha 1', 'Wenceslas Square', '200', 'Praha', '110 00', 'Česká republika');

INSERT INTO Role (roid, nazev, popis, aktivni) VALUES
(1, 'Podezřelý', 'Osoba podezřelá z trestného činu', 1),
(2, 'Oběť', 'Oběť trestného činu', 1),
(3, 'Svědek', 'Svědek trestného činu', 1),
(4, 'Vyšetřovatel', 'Pracovník vyšetřování', 1),
(5, 'Státní zástupce', 'Státní zástupce v kauze', 1);

INSERT INTO Clovek (cid, rodne_cislo, jmeno, prijmeni, datum_narozeni, misto_narozeni, pohlavi, statni_obcanstvi, adresa_trvala, adresa_aktualni, vyska, vaha, barva_oci, barva_vlasu, rizikovy_level, pocet_pripadu, pocet_odsouzeni, datum_registrace, autor_posledni_aktualizace) VALUES
(1, '9001011234', 'Jan', 'Novák', '1990-01-01', 'Praha', 'M', 'CZ', 'Nerudova 456, 118 00 Praha 1', 'Nerudova 456, 118 00 Praha 1', 180, 85, 'hnědé', 'tmavé', 3, 2, 1, GETDATE(), 'admin'),
(2, '8505231567', 'Marie', 'Svobodová', '1985-05-23', 'Brno', 'Ž', 'CZ', 'Václavské náměstí 123, 110 00 Praha 1', 'Václavské náměstí 123, 110 00 Praha 1', 170, 65, 'modré', 'blond', 1, 0, 0, GETDATE(), 'admin'),
(3, '7512204789', 'Petr', 'Dvořák', '1975-12-20', 'Ostrava', 'M', 'CZ', 'Dlouhá 789, 130 00 Praha 3', 'Dlouhá 789, 130 00 Praha 3', 185, 92, 'zelené', 'hnědé', 5, 5, 3, GETDATE(), 'admin'),
(4, '8803051001', 'Anna', 'Kuchařová', '1988-03-05', 'Plzeň', 'Ž', 'CZ', 'Pobřežní 100, 186 00 Praha 8', 'Pobřežní 100, 186 00 Praha 8', 165, 58, 'hnědé', 'černé', 0, 0, 0, GETDATE(), 'admin'),
(5, '9111151234', 'Viktor', 'Horák', '1991-11-15', 'Liberec', 'M', 'CZ', 'Wenceslas Square 200, 110 00 Praha 1', 'Wenceslas Square 200, 110 00 Praha 1', 188, 88, 'hnědé', 'tmavé', 4, 3, 2, GETDATE(), 'admin');

INSERT INTO Pripad (pid, cislo_pripadu, datum_zahajeni, datum_ukonceni, stav, priorita, typ_pripadu, popis, vedouci_pripad, autor_posledni_aktualizace) VALUES
(1, 'P2024-0001', '2024-01-15', NULL, 'Probíhající', 1, 'Krádež', 'Vloupání do domu v Praze 1', 'Jan Nováček', 'admin'),
(2, 'P2024-0002', '2024-02-20', '2024-03-10', 'Uzavřeno', 2, 'Podvod', 'Podvodné převody peněz', 'Petra Svobodová', 'admin'),
(3, 'P2024-0003', '2024-03-01', NULL, 'Probíhající', 1, 'Násilí', 'Fyzické napadení na ulici', 'Josef Dvořák', 'admin');

INSERT INTO Zlocin (zid, zavaznost, nazev, typ, datum_zlocinu, misto_zlocinu, trestni_stupen, autor_posledni_aktualizace) VALUES
(1, 5, 'Vloupání do obytného domu', 'Krádež', '2024-01-10', 'Nerudova 456, 118 00 Praha 1', 'Těžký zločin', 'admin'),
(2, 3, 'Padělání dokumentů', 'Podvod', '2024-02-15', 'Václavské náměstí 123, 110 00 Praha 1', 'Středně těžký', 'admin'),
(3, 4, 'Napadení osoby v noci', 'Násilí', '2024-02-28', 'Dlouhá 789, 130 00 Praha 3', 'Těžký zločin', 'admin');

INSERT INTO Dukaz (evid, typ, popis, datum_ziskani, misto_ziskani, zodpovedna_osoba, stav, datum_registrace, autor_posledni_aktualizace) VALUES
(1, 'Fotografie', 'Snímky místa činu', '2024-01-11', 'Nerudova 456, 118 00 Praha 1', 1, 'Archivován', GETDATE(), 'admin'),
(2, 'Doklad', 'Padělané bankovní výpisy', '2024-02-21', 'Václavské náměstí 123, 110 00 Praha 1', 2, 'Na zkoušce', GETDATE(), 'admin'),
(3, 'Video záznam', 'Kamerový záznam z místa činu', '2024-03-01', 'Dlouhá 789, 130 00 Praha 3', 3, 'K analýze', GETDATE(), 'admin'),
(4, 'Soupis věcí', 'Seznam odcizených věcí', '2024-01-12', 'Nerudova 456, 118 00 Praha 1', 1, 'Archivován', GETDATE(), 'admin');

-- ======== DŮSLEDKY ========
INSERT INTO Dusledek (cons_id, nazev, typ, delka, popis, autor_posledni_aktualizace) VALUES
(1, 'Vězení', 'Trestní sankce', 60, 'Poslání do vězení na 60 měsíců', 'admin'),
(2, 'Pokuta', 'Finační sankce', NULL, 'Finanční pokuta 100 000 Kč', 'admin'),
(3, 'Dohled', 'Dohled', 24, 'Dohled státu po dobu 24 měsíců', 'admin');

-- ======== VZTAHY - Clovek_Pripad ========
INSERT INTO Clovek_Pripad (cid, pid, roid) VALUES
(1, 1, 1),  -- Jan Novák je podezřelý v PR-2024-001
(2, 1, 2),  -- Marie Svobodová je oběť v PR-2024-001
(3, 1, 4),  -- Petr Dvořák je vyšetřovatel v PR-2024-001
(1, 2, 1),  -- Jan Novák je podezřelý v PR-2024-002
(4, 2, 2),  -- Anna Kuchařová je oběť v PR-2024-002
(3, 3, 1),  -- Petr Dvořák je podezřelý v PR-2024-003
(5, 3, 4);  -- Viktor Horák je vyšetřovatel v PR-2024-003

-- ======== VZTAHY - Pripad_Zlocin ========
INSERT INTO Pripad_Zlocin (pid, zid) VALUES
(1, 1),  -- Případ 1 obsahuje Zločin 1 (Vloupání)
(2, 2),  -- Případ 2 obsahuje Zločin 2 (Padělání)
(3, 3);  -- Případ 3 obsahuje Zločin 3 (Napadení)

-- ======== VZTAHY - Pripad_Dukaz ========
INSERT INTO Pripad_Dukaz (pid, evid) VALUES
(1, 1),  -- Případ 1 - Důkaz 1 (Fotografie)
(1, 4),  -- Případ 1 - Důkaz 4 (Soupis věcí)
(2, 2),  -- Případ 2 - Důkaz 2 (Doklad)
(3, 3);  -- Případ 3 - Důkaz 3 (Video záznam)

-- ======== VZTAHY - Dusledek_Pripad ========
INSERT INTO Dusledek_Pripad (cid, pid, cons_id) VALUES
(1, 1, 1),  -- Jan Novák má důsledek "Vězení" v případě 1
(1, 2, 2),  -- Jan Novák má důsledek "Pokuta" v případě 2
(3, 3, 3);  -- Petr Dvořák má důsledek "Dohled" v případě 3

GO
