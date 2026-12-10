using System.Net.Sockets;
using Common.Communication;
using Common.Domain;
using Common.Dto;
using Server.SystemOperations;

namespace Server;

public class ClientHandler
{
    private readonly Socket soket;
    private readonly JsonNetworkSerializer serializer;
    private int zatvoren = 0;
    private Korisnik? prijavljeniKorisnik;

    // Jedan korisnik ne može biti prijavljen na dva klijenta istovremeno
    private static readonly HashSet<int> aktivniKorisnici = [];
    private static readonly object bravaKorisnika = new();

    public string Adresa { get; }

    public event Action<ClientHandler>? Odjavljen;
    public event Action<string>? NovaPoruka;

    public ClientHandler(Socket soket)
    {
        this.soket = soket;
        serializer = new JsonNetworkSerializer(soket);
        Adresa = soket.RemoteEndPoint?.ToString() ?? "nepoznato";
    }

    public void Obradi()
    {
        try
        {
            serializer.Posalji(Response.Uspeh(Opcije.ZaGosta(), "Uspešno ste povezani na server."));

            while (true)
            {
                Request zahtev = serializer.Primi<Request>();

                if (zahtev.Operacija == Operation.Kraj)
                    break;

                serializer.Posalji(ObradiZahtev(zahtev));
            }
        }
        catch (Exception)
        {
            // Klijent je prekinuo vezu ili je server zaustavljen
        }
        finally
        {
            Zatvori();
        }
    }

    private Response ObradiZahtev(Request zahtev)
    {
        try
        {
            return zahtev.Operacija switch
            {
                Operation.VratiTrke => Response.Uspeh(Controller.Instanca.VratiSlobodnaMesta()),
                Operation.KreirajPrijavu => Response.Uspeh(
                    Controller.Instanca.KreirajPrijavu(Procitaj<Prijava>(zahtev), prijavljeniKorisnik),
                    "Prijava je uspešno kreirana."),
                Operation.VratiPrijave => Response.Uspeh(
                    Controller.Instanca.VratiPrijave(Procitaj<PretragaPrijavaDto>(zahtev))),
                Operation.Registracija => Registracija(zahtev),
                Operation.Login => Login(zahtev),
                Operation.Logout => Logout(),
                Operation.VratiMojePrijave => Response.Uspeh(
                    Controller.Instanca.VratiPrijaveKorisnika(ZahtevajPrijavu())),
                Operation.IzmeniPrijavu => Response.Uspeh(
                    Controller.Instanca.IzmeniPrijavu(Procitaj<Prijava>(zahtev), ZahtevajPrijavu()),
                    "Prijava je uspešno izmenjena."),
                Operation.OtkaziPrijavu => OtkaziPrijavu(zahtev),
                _ => Response.Greska($"Operacija {zahtev.Operacija} nije podržana.")
            };
        }
        catch (PoslovniIzuzetak ex)
        {
            return Response.Greska(ex.Message);
        }
        catch (Exception ex)
        {
            NovaPoruka?.Invoke($"Greška kod klijenta {Adresa}: {ex.Message}");
            return Response.Greska("Došlo je do greške na serveru. Pokušajte ponovo.");
        }
    }

    private Response Registracija(Request zahtev)
    {
        Korisnik korisnik = Controller.Instanca.Registruj(Procitaj<RegistracijaDto>(zahtev));
        NovaPoruka?.Invoke($"Registrovan je korisnik {korisnik.Username}.");
        return Response.Uspeh(korisnik, "Registracija je uspešna. Sada se možete prijaviti na sistem.");
    }

    private Response Login(Request zahtev)
    {
        if (prijavljeniKorisnik != null)
            throw new PoslovniIzuzetak("Već ste prijavljeni na sistem.");

        Korisnik korisnik = Controller.Instanca.Login(Procitaj<LoginDto>(zahtev));

        lock (bravaKorisnika)
        {
            if (!aktivniKorisnici.Add(korisnik.KorisnikId))
                throw new PoslovniIzuzetak("Korisnik je već prijavljen na drugom klijentu.");
        }

        prijavljeniKorisnik = korisnik;
        NovaPoruka?.Invoke($"Korisnik {korisnik.Username} se prijavio ({Adresa}).");

        var rezultat = new LoginRezultatDto { Korisnik = korisnik, Opcije = Opcije.ZaKorisnika() };
        return Response.Uspeh(rezultat, $"Dobro došli, {korisnik.Gradjanin.Ime}!");
    }

    private Response Logout()
    {
        Korisnik korisnik = ZahtevajPrijavu();
        OdjaviKorisnika();
        NovaPoruka?.Invoke($"Korisnik {korisnik.Username} se odjavio.");
        return Response.Uspeh(Opcije.ZaGosta(), "Uspešno ste se odjavili.");
    }

    private Response OtkaziPrijavu(Request zahtev)
    {
        Prijava prijava = Procitaj<Prijava>(zahtev);
        Controller.Instanca.OtkaziPrijavu(prijava.PrijavaId, ZahtevajPrijavu());
        return Response.Uspeh(poruka: "Prijava je otkazana.");
    }

    private Korisnik ZahtevajPrijavu()
        => prijavljeniKorisnik ?? throw new PoslovniIzuzetak("Morate biti prijavljeni na sistem.");

    private void OdjaviKorisnika()
    {
        if (prijavljeniKorisnik == null)
            return;

        lock (bravaKorisnika) aktivniKorisnici.Remove(prijavljeniKorisnik.KorisnikId);
        prijavljeniKorisnik = null;
    }

    private static T Procitaj<T>(Request zahtev) where T : class
        => JsonNetworkSerializer.ProcitajTip<T>(zahtev.Argument)
           ?? throw new PoslovniIzuzetak("Zahtev ne sadrži potrebne podatke.");

    public void Zatvori()
    {
        // Zatvori se može pozvati i iz handlera i iz servera, a izvršava se samo prvi put
        if (Interlocked.Exchange(ref zatvoren, 1) == 1)
            return;

        OdjaviKorisnika();

        try { soket.Shutdown(SocketShutdown.Both); } catch { }
        serializer.Zatvori();
        soket.Close();

        Odjavljen?.Invoke(this);
    }
}
