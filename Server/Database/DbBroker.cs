using Common.Domain;
using Microsoft.Data.SqlClient;

namespace Server.Database;

// Sav rad sa bazom je u ovoj klasi. Svaka metoda je jedan SQL upit.
// Vrednosti se uvek šalju kao parametri (@naziv), nikad spajanjem stringova,
// pa SQL injection nije moguć.
public class DbBroker
{
    private SqlConnection konekcija;
    private SqlTransaction transakcija;

    // Upit za prijavu zajedno sa podacima o trci i građaninu (JOIN)
    private const string UpitPrijave = @"
        SELECT p.PrijavaId, p.Email, p.VelicinaMajice, p.Paket, p.StartniBroj,
               p.DatumPrijave, p.Otkazana, p.KorisnikId,
               t.TrkaId, t.Naziv, t.DuzinaKm, t.DatumVremeStarta, t.BrojMesta, t.BrojVipMesta,
               g.JMBG, g.Ime, g.Prezime
        FROM Prijava p
        JOIN Trka t ON t.TrkaId = p.TrkaId
        JOIN Gradjanin g ON g.JMBG = p.JMBG ";

    public DbBroker(SqlConnection konekcija, SqlTransaction transakcija)
    {
        this.konekcija = konekcija;
        this.transakcija = transakcija;
    }

    private SqlCommand NovaKomanda(string upit)
    {
        return new SqlCommand(upit, konekcija, transakcija);
    }

    // ---------------------------------------------------------- Trka

    public List<Trka> VratiTrke()
    {
        SqlCommand komanda = NovaKomanda("SELECT * FROM Trka ORDER BY DatumVremeStarta");
        List<Trka> trke = new List<Trka>();
        using (SqlDataReader citac = komanda.ExecuteReader())
        {
            while (citac.Read())
            {
                trke.Add(ProcitajTrku(citac));
            }
        }
        return trke;
    }

    public Trka VratiTrku(int trkaId)
    {
        SqlCommand komanda = NovaKomanda("SELECT * FROM Trka WHERE TrkaId = @id");
        komanda.Parameters.AddWithValue("@id", trkaId);
        using (SqlDataReader citac = komanda.ExecuteReader())
        {
            if (citac.Read())
            {
                return ProcitajTrku(citac);
            }
        }
        return null;
    }

    private Trka ProcitajTrku(SqlDataReader citac)
    {
        Trka trka = new Trka();
        trka.TrkaId = (int)citac["TrkaId"];
        trka.Naziv = (string)citac["Naziv"];
        trka.DuzinaKm = (decimal)citac["DuzinaKm"];
        trka.DatumVremeStarta = (DateTime)citac["DatumVremeStarta"];
        trka.BrojMesta = (int)citac["BrojMesta"];
        trka.BrojVipMesta = (int)citac["BrojVipMesta"];
        return trka;
    }

    // ---------------------------------------------------------- Gradjanin

    public Gradjanin VratiGradjanina(string jmbg)
    {
        SqlCommand komanda = NovaKomanda("SELECT * FROM Gradjanin WHERE JMBG = @jmbg");
        komanda.Parameters.AddWithValue("@jmbg", jmbg);
        using (SqlDataReader citac = komanda.ExecuteReader())
        {
            if (citac.Read())
            {
                Gradjanin gradjanin = new Gradjanin();
                gradjanin.JMBG = (string)citac["JMBG"];
                gradjanin.Ime = (string)citac["Ime"];
                gradjanin.Prezime = (string)citac["Prezime"];
                return gradjanin;
            }
        }
        return null;
    }

    // ---------------------------------------------------------- Prijava

    public int BrojAktivnihPrijava(int trkaId, Paket paket)
    {
        SqlCommand komanda = NovaKomanda(
            "SELECT COUNT(*) FROM Prijava WHERE TrkaId = @trka AND Paket = @paket AND Otkazana = 0");
        komanda.Parameters.AddWithValue("@trka", trkaId);
        komanda.Parameters.AddWithValue("@paket", paket.ToString());
        return (int)komanda.ExecuteScalar();
    }

    public int SledeciStartniBroj(int trkaId)
    {
        // Najveći dosadašnji broj + 1 (računaju se i otkazane, da se broj ne ponovi)
        SqlCommand komanda = NovaKomanda(
            "SELECT ISNULL(MAX(StartniBroj), 0) + 1 FROM Prijava WHERE TrkaId = @trka");
        komanda.Parameters.AddWithValue("@trka", trkaId);
        return (int)komanda.ExecuteScalar();
    }

    public int SacuvajPrijavu(Prijava prijava)
    {
        SqlCommand komanda = NovaKomanda(@"
            INSERT INTO Prijava (TrkaId, JMBG, Email, VelicinaMajice, Paket, StartniBroj,
                                 DatumPrijave, Otkazana, KorisnikId)
            OUTPUT INSERTED.PrijavaId
            VALUES (@trka, @jmbg, @email, @majica, @paket, @broj, @datum, 0, @korisnik)");
        komanda.Parameters.AddWithValue("@trka", prijava.Trka.TrkaId);
        komanda.Parameters.AddWithValue("@jmbg", prijava.Gradjanin.JMBG);
        komanda.Parameters.AddWithValue("@email", prijava.Email);
        komanda.Parameters.AddWithValue("@majica", prijava.VelicinaMajice.ToString());
        komanda.Parameters.AddWithValue("@paket", prijava.Paket.ToString());
        komanda.Parameters.AddWithValue("@broj", prijava.StartniBroj);
        komanda.Parameters.AddWithValue("@datum", prijava.DatumPrijave);
        if (prijava.KorisnikId == null)
        {
            komanda.Parameters.AddWithValue("@korisnik", DBNull.Value);
        }
        else
        {
            komanda.Parameters.AddWithValue("@korisnik", prijava.KorisnikId);
        }

        // OUTPUT INSERTED.PrijavaId vraća Id novog reda
        return (int)komanda.ExecuteScalar();
    }

    public void IzmeniPrijavu(Prijava prijava)
    {
        SqlCommand komanda = NovaKomanda(@"
            UPDATE Prijava
            SET TrkaId = @trka, StartniBroj = @broj, VelicinaMajice = @majica
            WHERE PrijavaId = @id");
        komanda.Parameters.AddWithValue("@trka", prijava.Trka.TrkaId);
        komanda.Parameters.AddWithValue("@broj", prijava.StartniBroj);
        komanda.Parameters.AddWithValue("@majica", prijava.VelicinaMajice.ToString());
        komanda.Parameters.AddWithValue("@id", prijava.PrijavaId);
        komanda.ExecuteNonQuery();
    }

    // Prijava se ne briše, samo se označi kao otkazana
    public void OtkaziPrijavu(int prijavaId)
    {
        SqlCommand komanda = NovaKomanda("UPDATE Prijava SET Otkazana = 1 WHERE PrijavaId = @id");
        komanda.Parameters.AddWithValue("@id", prijavaId);
        komanda.ExecuteNonQuery();
    }

    public Prijava VratiPrijavu(int prijavaId)
    {
        SqlCommand komanda = NovaKomanda(UpitPrijave + "WHERE p.PrijavaId = @id");
        komanda.Parameters.AddWithValue("@id", prijavaId);
        List<Prijava> prijave = ProcitajPrijave(komanda);
        if (prijave.Count == 0)
        {
            return null;
        }
        return prijave[0];
    }

    // Aktivne (neotkazane) prijave jedne osobe
    public List<Prijava> VratiAktivnePrijave(string jmbg)
    {
        SqlCommand komanda = NovaKomanda(UpitPrijave +
            "WHERE p.JMBG = @jmbg AND p.Otkazana = 0 ORDER BY t.DatumVremeStarta");
        komanda.Parameters.AddWithValue("@jmbg", jmbg);
        return ProcitajPrijave(komanda);
    }

    public List<Prijava> VratiAktivnePrijave(string jmbg, string email)
    {
        SqlCommand komanda = NovaKomanda(UpitPrijave +
            "WHERE p.JMBG = @jmbg AND p.Email = @email AND p.Otkazana = 0 ORDER BY t.DatumVremeStarta");
        komanda.Parameters.AddWithValue("@jmbg", jmbg);
        komanda.Parameters.AddWithValue("@email", email);
        return ProcitajPrijave(komanda);
    }

    private List<Prijava> ProcitajPrijave(SqlCommand komanda)
    {
        List<Prijava> prijave = new List<Prijava>();
        using (SqlDataReader citac = komanda.ExecuteReader())
        {
            while (citac.Read())
            {
                Prijava prijava = new Prijava();
                prijava.PrijavaId = (int)citac["PrijavaId"];
                prijava.Email = (string)citac["Email"];
                prijava.VelicinaMajice = Enum.Parse<VelicinaMajice>((string)citac["VelicinaMajice"]);
                prijava.Paket = Enum.Parse<Paket>((string)citac["Paket"]);
                prijava.StartniBroj = (int)citac["StartniBroj"];
                prijava.DatumPrijave = (DateTime)citac["DatumPrijave"];
                prijava.Otkazana = (bool)citac["Otkazana"];
                if (citac["KorisnikId"] != DBNull.Value)
                {
                    prijava.KorisnikId = (int)citac["KorisnikId"];
                }

                prijava.Trka = ProcitajTrku(citac);

                prijava.Gradjanin = new Gradjanin();
                prijava.Gradjanin.JMBG = (string)citac["JMBG"];
                prijava.Gradjanin.Ime = (string)citac["Ime"];
                prijava.Gradjanin.Prezime = (string)citac["Prezime"];

                prijave.Add(prijava);
            }
        }
        return prijave;
    }

    // ---------------------------------------------------------- Korisnik

    public Korisnik VratiKorisnika(string username)
    {
        SqlCommand komanda = NovaKomanda(@"
            SELECT k.KorisnikId, k.Username, k.PasswordHash, k.Email, g.JMBG, g.Ime, g.Prezime
            FROM Korisnik k
            JOIN Gradjanin g ON g.JMBG = k.JMBG
            WHERE k.Username = @username");
        komanda.Parameters.AddWithValue("@username", username);
        using (SqlDataReader citac = komanda.ExecuteReader())
        {
            if (citac.Read())
            {
                Korisnik korisnik = new Korisnik();
                korisnik.KorisnikId = (int)citac["KorisnikId"];
                korisnik.Username = (string)citac["Username"];
                korisnik.PasswordHash = (string)citac["PasswordHash"];
                korisnik.Email = (string)citac["Email"];
                korisnik.Gradjanin = new Gradjanin();
                korisnik.Gradjanin.JMBG = (string)citac["JMBG"];
                korisnik.Gradjanin.Ime = (string)citac["Ime"];
                korisnik.Gradjanin.Prezime = (string)citac["Prezime"];
                return korisnik;
            }
        }
        return null;
    }

    public bool PostojiKorisnikSaJmbg(string jmbg)
    {
        SqlCommand komanda = NovaKomanda("SELECT COUNT(*) FROM Korisnik WHERE JMBG = @jmbg");
        komanda.Parameters.AddWithValue("@jmbg", jmbg);
        return (int)komanda.ExecuteScalar() > 0;
    }

    public int SacuvajKorisnika(Korisnik korisnik)
    {
        SqlCommand komanda = NovaKomanda(@"
            INSERT INTO Korisnik (Username, PasswordHash, JMBG, Email)
            OUTPUT INSERTED.KorisnikId
            VALUES (@username, @hash, @jmbg, @email)");
        komanda.Parameters.AddWithValue("@username", korisnik.Username);
        komanda.Parameters.AddWithValue("@hash", korisnik.PasswordHash);
        komanda.Parameters.AddWithValue("@jmbg", korisnik.Gradjanin.JMBG);
        komanda.Parameters.AddWithValue("@email", korisnik.Email);
        return (int)komanda.ExecuteScalar();
    }
}
