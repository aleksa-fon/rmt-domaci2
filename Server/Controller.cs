using Common.Domain;
using Common.Dto;
using Server.SystemOperations;

namespace Server;

// Kontroler je jedina ulazna tačka za poslovnu logiku.
// ClientHandler poziva kontroler, a kontroler pokreće odgovarajuću sistemsku operaciju.
public class Controller
{
    // Singleton: postoji samo jedan kontroler za ceo server
    private static Controller instance = new Controller();

    public static Controller Instance
    {
        get { return instance; }
    }

    private Controller()
    {
    }

    public List<SlobodnaMestaDto> VratiSlobodnaMesta()
    {
        VratiSlobodnaMestaSO so = new VratiSlobodnaMestaSO();
        so.Izvrsi();
        return so.Rezultat;
    }

    public Prijava KreirajPrijavu(Prijava prijava, Korisnik korisnik)
    {
        KreirajPrijavuSO so = new KreirajPrijavuSO(prijava, korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public List<Prijava> VratiPrijave(PretragaPrijavaDto pretraga)
    {
        VratiPrijaveSO so = new VratiPrijaveSO(pretraga);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Korisnik Registruj(RegistracijaDto podaci)
    {
        RegistrujKorisnikaSO so = new RegistrujKorisnikaSO(podaci);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Korisnik Login(LoginDto podaci)
    {
        LoginSO so = new LoginSO(podaci);
        so.Izvrsi();
        return so.Rezultat;
    }

    public List<Prijava> VratiPrijaveKorisnika(Korisnik korisnik)
    {
        VratiPrijaveKorisnikaSO so = new VratiPrijaveKorisnikaSO(korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Prijava IzmeniPrijavu(Prijava izmena, Korisnik korisnik)
    {
        IzmeniPrijavuSO so = new IzmeniPrijavuSO(izmena, korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public void OtkaziPrijavu(int prijavaId, Korisnik korisnik)
    {
        OtkaziPrijavuSO so = new OtkaziPrijavuSO(prijavaId, korisnik);
        so.Izvrsi();
    }
}
