using System.Net.Sockets;
using Common.Communication;
using Common.Domain;
using Common.Dto;
using Server.SystemOperations;

namespace Server;

// Opslužuje jednog klijenta. Radi u svojoj niti.
public class ClientHandler
{
    private Socket soket;
    private JsonNetworkSerializer serializer;
    private bool zatvoren = false;
    private object brava = new object();

    // Korisnik koji se prijavio sa ovog klijenta (null ako je gost)
    private Korisnik prijavljeniKorisnik = null;

    public string Adresa { get; private set; }

    public event Action<ClientHandler> Odjavljen;
    public event Action<string> NovaPoruka;

    public ClientHandler(Socket soket)
    {
        this.soket = soket;
        serializer = new JsonNetworkSerializer(soket);
        Adresa = soket.RemoteEndPoint.ToString();
    }

    public void Obradi()
    {
        try
        {
            // Odmah po povezivanju šaljemo poruku i opcije
            serializer.Posalji(Response.Uspeh(Opcije.ZaGosta(), "Uspešno ste povezani na server."));

            while (true)
            {
                Request zahtev = serializer.Primi<Request>();

                if (zahtev.Operacija == Operation.Kraj)
                {
                    break;
                }

                Response odgovor = ObradiZahtev(zahtev);
                serializer.Posalji(odgovor);
            }
        }
        catch (Exception)
        {
            // Klijent je ugasio aplikaciju ili je server zaustavljen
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
            switch (zahtev.Operacija)
            {
                case Operation.VratiTrke:
                    return Response.Uspeh(Controller.Instance.VratiSlobodnaMesta());

                case Operation.KreirajPrijavu:
                {
                    Prijava prijava = JsonNetworkSerializer.ProcitajTip<Prijava>(zahtev.Argument);
                    Prijava kreirana = Controller.Instance.KreirajPrijavu(prijava, prijavljeniKorisnik);
                    return Response.Uspeh(kreirana, "Prijava je uspešno kreirana.");
                }

                case Operation.VratiPrijave:
                {
                    PretragaPrijavaDto pretraga = JsonNetworkSerializer.ProcitajTip<PretragaPrijavaDto>(zahtev.Argument);
                    return Response.Uspeh(Controller.Instance.VratiPrijave(pretraga));
                }

                case Operation.Registracija:
                {
                    RegistracijaDto podaci = JsonNetworkSerializer.ProcitajTip<RegistracijaDto>(zahtev.Argument);
                    Korisnik novi = Controller.Instance.Registruj(podaci);
                    Javi("Registrovan je korisnik " + novi.Username + ".");
                    return Response.Uspeh(novi, "Registracija je uspešna.");
                }

                case Operation.Login:
                {
                    LoginDto podaci = JsonNetworkSerializer.ProcitajTip<LoginDto>(zahtev.Argument);
                    prijavljeniKorisnik = Controller.Instance.Login(podaci);
                    Javi("Korisnik " + prijavljeniKorisnik.Username + " se prijavio.");
                    return Response.Uspeh(prijavljeniKorisnik, "Dobro došli, " + prijavljeniKorisnik.Gradjanin.Ime + "!");
                }

                case Operation.Logout:
                    ProveriDaJePrijavljen();
                    Javi("Korisnik " + prijavljeniKorisnik.Username + " se odjavio.");
                    prijavljeniKorisnik = null;
                    return Response.Uspeh(null, "Uspešno ste se odjavili.");

                case Operation.VratiMojePrijave:
                    ProveriDaJePrijavljen();
                    return Response.Uspeh(Controller.Instance.VratiPrijaveKorisnika(prijavljeniKorisnik));

                case Operation.IzmeniPrijavu:
                {
                    ProveriDaJePrijavljen();
                    Prijava izmena = JsonNetworkSerializer.ProcitajTip<Prijava>(zahtev.Argument);
                    Prijava izmenjena = Controller.Instance.IzmeniPrijavu(izmena, prijavljeniKorisnik);
                    return Response.Uspeh(izmenjena, "Prijava je uspešno izmenjena.");
                }

                case Operation.OtkaziPrijavu:
                {
                    ProveriDaJePrijavljen();
                    int prijavaId = JsonNetworkSerializer.ProcitajTip<int>(zahtev.Argument);
                    Controller.Instance.OtkaziPrijavu(prijavaId, prijavljeniKorisnik);
                    return Response.Uspeh(null, "Prijava je otkazana.");
                }

                default:
                    return Response.Greska("Nepoznata operacija.");
            }
        }
        catch (PoslovniIzuzetak ex)
        {
            // Prekršeno pravilo (npr. nema mesta) - poruku šaljemo korisniku
            return Response.Greska(ex.Message);
        }
        catch (Exception ex)
        {
            // Neočekivana greška (npr. baza nije dostupna) - detalje pišemo u log servera
            Javi("Greška kod klijenta " + Adresa + ": " + ex.Message);
            return Response.Greska("Došlo je do greške na serveru. Pokušajte ponovo.");
        }
    }

    // Klijent ne šalje ko je on - server to zna iz polja prijavljeniKorisnik
    private void ProveriDaJePrijavljen()
    {
        if (prijavljeniKorisnik == null)
        {
            throw new PoslovniIzuzetak("Morate biti prijavljeni na sistem.");
        }
    }

    public void Zatvori()
    {
        // Zatvori se može pozvati dva puta (iz ove niti i iz servera), a treba samo jednom
        lock (brava)
        {
            if (zatvoren)
            {
                return;
            }
            zatvoren = true;
        }

        try
        {
            soket.Shutdown(SocketShutdown.Both);
        }
        catch
        {
        }
        serializer.Zatvori();
        soket.Close();

        if (Odjavljen != null)
        {
            Odjavljen(this);
        }
    }

    private void Javi(string poruka)
    {
        if (NovaPoruka != null)
        {
            NovaPoruka(poruka);
        }
    }
}
