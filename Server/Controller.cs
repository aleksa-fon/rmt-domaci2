using Common.Domain;
using Common.Dto;
using Server.SystemOperations;

namespace Server;

// Singleton + Facade: jedina ulazna tačka za sistemske operacije.
// ClientHandler ne zna koje sistemske operacije postoje ni kako rade.
public sealed class Controller
{
    private static readonly Lazy<Controller> instanca = new(() => new Controller());
    public static Controller Instanca => instanca.Value;

    private Controller() { }

    public List<SlobodnaMestaDto> VratiSlobodnaMesta()
    {
        var so = new VratiSlobodnaMestaSO();
        so.Izvrsi();
        return so.Rezultat;
    }

    public Prijava KreirajPrijavu(Prijava prijava, Korisnik? korisnik)
    {
        var so = new KreirajPrijavuSO(prijava, korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public List<Prijava> VratiPrijave(PretragaPrijavaDto pretraga)
    {
        var so = new VratiPrijaveSO(pretraga);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Korisnik Registruj(RegistracijaDto podaci)
    {
        var so = new RegistrujKorisnikaSO(podaci);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Korisnik Login(LoginDto podaci)
    {
        var so = new LoginSO(podaci);
        so.Izvrsi();
        return so.Rezultat;
    }

    public List<Prijava> VratiPrijaveKorisnika(Korisnik korisnik)
    {
        var so = new VratiPrijaveKorisnikaSO(korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public Prijava IzmeniPrijavu(Prijava izmena, Korisnik korisnik)
    {
        var so = new IzmeniPrijavuSO(izmena, korisnik);
        so.Izvrsi();
        return so.Rezultat;
    }

    public void OtkaziPrijavu(int prijavaId, Korisnik korisnik)
    {
        new OtkaziPrijavuSO(prijavaId, korisnik).Izvrsi();
    }
}
