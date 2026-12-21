# Beogradski maraton 2027 – prijava trkača

Domaći zadatak 2 iz Mrežnog programiranja: klijent-server aplikacija (C#, .NET 10, Windows Forms, ADO.NET)
za prijavu trkača na Beogradski maraton 2027. Urađeni su osnovni zahtev i dodatni zahtevi 1, 2 i 3.

## Pokretanje

1. U SQL Serveru pokrenuti skriptu `Database/01_CreateDatabase.sql` (pravi bazu `MaratonDB`, tabele i početne podatke).
2. Po potrebi promeniti connection string u `Server/Database/DbKonfiguracija.cs`
   (podrazumevano je `(localdb)\MSSQLLocalDB`).
3. Pokrenuti projekat **Server** i kliknuti *Pokreni server* (port 9992, `Common/Communication/Konfiguracija.cs`).
4. Pokrenuti jedan ili više primeraka projekta **Client**.

Može i preko `Pokreni.bat`: pokreće server, a zatim opcija `2` pokreće novog klijenta, a `0` gasi sve.

Potvrde o prijavi (.txt) se čuvaju u folderu `Dokumenti\Beogradski maraton 2027`.

## Struktura

| Projekat | Sadržaj |
|---|---|
| `Common` | domenske klase (`Trka`, `Gradjanin`, `Korisnik`, `Prijava`), `Request`/`Response`, `Operation`, DTO klase, provera JMBG-a i e-maila |
| `Server` | `MrezniServer` (prihvata klijente), `ClientHandler` (nit po klijentu), `Controller`, sistemske operacije, `DbBroker` (SQL upiti), `Pravila` |
| `Client` | `Communication` (sva komunikacija sa serverom) i forme |

## Paterni

- **Singleton** – `Controller` na serveru i `Communication` na klijentu
- **Template Method** – `SystemOperationBase.Izvrsi()`: konekcija → transakcija → `Validiraj()` → `IzvrsiOperaciju()` → commit/rollback
- **DTO** – `Request`, `Response` i klase iz `Common/Dto`

## Poslovna pravila

- Broj mesta: polumaraton 30, trka na 10 km 40, maraton 20, uz još po 5 VIP mesta za svaku trku.
- Prijave, izmene i otkazivanja se zatvaraju 48h pre starta trke.
- Jedna osoba može imati najviše jednu prijavu po danu (polumaraton i trka na 10 km su istog dana).
- Ime i prezime moraju da se poklope sa JMBG-om u bazi građana (tabela `Gradjanin`).
- Startninu plaćaju osobe od 18 do 70 godina; godine se računaju na dan trke iz JMBG-a.
- VIP paket mogu da izaberu samo registrovani korisnici.
- Status prijave: *u obradi*, *zaključana* (manje od 48h do starta), *završena* (trka je počela).
- Korisničko ime i JMBG korisnika su jedinstveni; u bazi se čuva SHA-256 hash šifre.
- Otkazana prijava ostaje u bazi (`Otkazana = 1`) i oslobađa mesto.

## Test podaci (baza građana)

| JMBG | Ime i prezime | Godine na dan trke | Startnina |
|---|---|---|---|
| 1503990710010 | Marko Petrović | 37 | plaća |
| 2207985715026 | Jelena Jovanović | 41 | plaća |
| 0101010710031 | Luka Nikolić | 17 | ne plaća |
| 3004009715041 | Ana Ilić | 17 (puni 18 posle trke) | ne plaća |
| 0510952710050 | Dragan Marković | 74 | ne plaća |
| 1206957715061 | Milica Stojanović | 69 | plaća |
| 0808012710078 | Nikola Pavlović | 14 | ne plaća |
| 1704988715086 | Ivana Đorđević | 39 (rođendan na dan trke) | plaća |
