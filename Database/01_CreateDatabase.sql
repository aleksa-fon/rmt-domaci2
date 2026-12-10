IF DB_ID('MaratonDB') IS NULL
    CREATE DATABASE MaratonDB;
GO
USE MaratonDB;
GO

DROP TABLE IF EXISTS Prijava;
DROP TABLE IF EXISTS Korisnik;
DROP TABLE IF EXISTS Trka;
DROP TABLE IF EXISTS Gradjanin;
GO

CREATE TABLE Gradjanin (
    JMBG     CHAR(13)      NOT NULL PRIMARY KEY,
    Ime      NVARCHAR(50)  NOT NULL,
    Prezime  NVARCHAR(50)  NOT NULL
);

CREATE TABLE Trka (
    TrkaId           INT IDENTITY(1,1) PRIMARY KEY,
    Naziv            NVARCHAR(50)  NOT NULL UNIQUE,
    DuzinaKm         DECIMAL(6,3)  NOT NULL,
    DatumVremeStarta DATETIME2(0)  NOT NULL,
    BrojMesta        INT           NOT NULL CHECK (BrojMesta > 0),
    BrojVipMesta     INT           NOT NULL DEFAULT 5 CHECK (BrojVipMesta >= 0)
);

CREATE TABLE Korisnik (
    KorisnikId   INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)   NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256)  NOT NULL,
    JMBG         CHAR(13)       NOT NULL UNIQUE REFERENCES Gradjanin(JMBG),
    Email        NVARCHAR(100)  NOT NULL
);

CREATE TABLE Prijava (
    PrijavaId      INT IDENTITY(1,1) PRIMARY KEY,
    TrkaId         INT           NOT NULL REFERENCES Trka(TrkaId),
    JMBG           CHAR(13)      NOT NULL REFERENCES Gradjanin(JMBG),
    Email          NVARCHAR(100) NOT NULL,
    VelicinaMajice NVARCHAR(2)   NOT NULL CHECK (VelicinaMajice IN ('S','M','L','XL')),
    Paket          NVARCHAR(10)  NOT NULL DEFAULT 'Obican' CHECK (Paket IN ('Obican','VIP')),
    StartniBroj    INT           NOT NULL,
    DatumPrijave   DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME(),
    Otkazana       BIT           NOT NULL DEFAULT 0,
    KorisnikId     INT           NULL REFERENCES Korisnik(KorisnikId),
    CONSTRAINT UQ_Prijava_StartniBroj UNIQUE (TrkaId, StartniBroj)
);
GO

INSERT INTO Trka (Naziv, DuzinaKm, DatumVremeStarta, BrojMesta, BrojVipMesta) VALUES
(N'Polumaraton',   21.097, '2027-04-17T09:00:00', 30, 5),
(N'Trka na 10 km', 10.000, '2027-04-17T18:00:00', 40, 5),
(N'Maraton',       42.195, '2027-04-18T08:00:00', 20, 5);

-- Svi JMBG-ovi imaju ispravnu kontrolnu cifru.
-- U komentaru je uzrast na dan trke (17.04.2027), za testiranje startnine.
INSERT INTO Gradjanin (JMBG, Ime, Prezime) VALUES
('1503990710010', N'Marko',  N'Petrović'),   -- 37 -> plaća
('2207985715026', N'Jelena', N'Jovanović'),  -- 41 -> plaća
('0101010710031', N'Luka',   N'Nikolić'),    -- 17 -> ne plaća
('3004009715041', N'Ana',    N'Ilić'),       -- 17, puni 18 posle trke -> ne plaća
('0510952710050', N'Dragan', N'Marković'),   -- 74 -> ne plaća
('1206957715061', N'Milica', N'Stojanović'), -- 69 -> plaća
('0808012710078', N'Nikola', N'Pavlović'),   -- 14 -> ne plaća
('1704988715086', N'Ivana',  N'Đorđević');   -- 39, rođendan na dan trke -> plaća
GO
