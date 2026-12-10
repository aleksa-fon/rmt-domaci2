using Common.Communication;
using Common.Domain;
using Common.Dto;

namespace Client;

// Facade: forme pozivaju tipizovane metode i ne znaju ništa o Request/Response
public sealed class ClientController
{
    private static readonly Lazy<ClientController> instanca = new(() => new ClientController());
    public static ClientController Instanca => instanca.Value;

    private ClientController() { }

    public bool Povezan => Communication.Instanca.Povezan;

    // Sesija: korisnik prijavljen na ovom klijentu (null za gosta)
    public Korisnik? PrijavljeniKorisnik { get; private set; }

    public (string Poruka, List<string> Opcije) Povezi()
    {
        PrijavljeniKorisnik = null;
        Response odgovor = Communication.Instanca.Povezi();
        return (odgovor.Poruka ?? "", ProcitajRezultat<List<string>>(odgovor));
    }

    public void Raskini() => Communication.Instanca.Raskini();

    public List<SlobodnaMestaDto> VratiSlobodnaMesta()
        => Posalji<List<SlobodnaMestaDto>>(Operation.VratiTrke);

    public Prijava KreirajPrijavu(Prijava prijava)
        => Posalji<Prijava>(Operation.KreirajPrijavu, prijava);

    public List<Prijava> VratiPrijave(PretragaPrijavaDto pretraga)
        => Posalji<List<Prijava>>(Operation.VratiPrijave, pretraga);

    public List<Prijava> VratiMojePrijave()
        => Posalji<List<Prijava>>(Operation.VratiMojePrijave);

    public Prijava IzmeniPrijavu(Prijava izmena)
        => Posalji<Prijava>(Operation.IzmeniPrijavu, izmena);

    public void OtkaziPrijavu(int prijavaId)
        => Izvrsi(Operation.OtkaziPrijavu, new Prijava { PrijavaId = prijavaId });

    public void Registruj(RegistracijaDto podaci)
        => Posalji<Korisnik>(Operation.Registracija, podaci);

    // Vraća opcije menija za prijavljenog korisnika
    public List<string> Login(LoginDto podaci)
    {
        LoginRezultatDto rezultat = Posalji<LoginRezultatDto>(Operation.Login, podaci);
        PrijavljeniKorisnik = rezultat.Korisnik;
        return rezultat.Opcije;
    }

    // Vraća opcije menija za gosta
    public List<string> Logout()
    {
        List<string> opcije = Posalji<List<string>>(Operation.Logout);
        PrijavljeniKorisnik = null;
        return opcije;
    }

    private static T Posalji<T>(Operation operacija, object? argument = null)
    {
        Response odgovor = Communication.Instanca.PosaljiZahtev(new Request(operacija, argument));
        return ProcitajRezultat<T>(odgovor);
    }

    // Za operacije koje ne vraćaju rezultat, samo uspeh ili grešku
    private static void Izvrsi(Operation operacija, object? argument = null)
    {
        Response odgovor = Communication.Instanca.PosaljiZahtev(new Request(operacija, argument));
        if (!odgovor.Uspesno)
            throw new ServerIzuzetak(odgovor.Poruka ?? "Server je odbio zahtev.");
    }

    private static T ProcitajRezultat<T>(Response odgovor)
    {
        if (!odgovor.Uspesno)
            throw new ServerIzuzetak(odgovor.Poruka ?? "Server je odbio zahtev.");

        return JsonNetworkSerializer.ProcitajTip<T>(odgovor.Rezultat)
            ?? throw new ServerIzuzetak("Server nije vratio očekivani rezultat.");
    }
}
