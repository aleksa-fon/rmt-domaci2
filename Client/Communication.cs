using System.Net.Sockets;
using Common.Communication;
using Common.Domain;
using Common.Dto;

namespace Client;

// Sva komunikacija klijenta sa serverom ide preko ove klase.
// Singleton: cela aplikacija koristi jednu konekciju ka serveru.
public class Communication
{
    private static Communication instance = new Communication();

    public static Communication Instance
    {
        get { return instance; }
    }

    private Socket soket;
    private JsonNetworkSerializer serializer;

    // Korisnik koji je prijavljen na ovom klijentu (null ako je gost)
    public Korisnik PrijavljeniKorisnik { get; private set; }

    public bool Povezan
    {
        get { return serializer != null; }
    }

    private Communication()
    {
    }

    // Vraća poruku dobrodošlice i opcije koje je poslao server
    public Response Povezi()
    {
        try
        {
            soket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            soket.Connect(Konfiguracija.Adresa, Konfiguracija.Port);
            serializer = new JsonNetworkSerializer(soket);
            PrijavljeniKorisnik = null;
            return serializer.Primi<Response>();
        }
        catch (Exception)
        {
            Prekini();
            throw new Exception("Server nije dostupan. Proverite da li je pokrenut.");
        }
    }

    // Šalje zahtev i vraća odgovor. Ako je server odbio zahtev, baca izuzetak sa njegovom porukom.
    private Response Posalji(Operation operacija, object argument)
    {
        if (serializer == null)
        {
            throw new Exception("Niste povezani na server.");
        }

        Response odgovor;
        try
        {
            serializer.Posalji(new Request(operacija, argument));
            odgovor = serializer.Primi<Response>();
        }
        catch (Exception)
        {
            Prekini();
            throw new Exception("Veza sa serverom je prekinuta.");
        }

        if (!odgovor.Uspesno)
        {
            throw new Exception(odgovor.Poruka);
        }
        return odgovor;
    }

    public List<SlobodnaMestaDto> VratiSlobodnaMesta()
    {
        Response odgovor = Posalji(Operation.VratiTrke, null);
        return JsonNetworkSerializer.ProcitajTip<List<SlobodnaMestaDto>>(odgovor.Rezultat);
    }

    public Prijava KreirajPrijavu(Prijava prijava)
    {
        Response odgovor = Posalji(Operation.KreirajPrijavu, prijava);
        return JsonNetworkSerializer.ProcitajTip<Prijava>(odgovor.Rezultat);
    }

    public List<Prijava> VratiPrijave(PretragaPrijavaDto pretraga)
    {
        Response odgovor = Posalji(Operation.VratiPrijave, pretraga);
        return JsonNetworkSerializer.ProcitajTip<List<Prijava>>(odgovor.Rezultat);
    }

    public void Registruj(RegistracijaDto podaci)
    {
        Posalji(Operation.Registracija, podaci);
    }

    public void Login(LoginDto podaci)
    {
        Response odgovor = Posalji(Operation.Login, podaci);
        PrijavljeniKorisnik = JsonNetworkSerializer.ProcitajTip<Korisnik>(odgovor.Rezultat);
    }

    public void Logout()
    {
        Posalji(Operation.Logout, null);
        PrijavljeniKorisnik = null;
    }

    public List<Prijava> VratiMojePrijave()
    {
        Response odgovor = Posalji(Operation.VratiMojePrijave, null);
        return JsonNetworkSerializer.ProcitajTip<List<Prijava>>(odgovor.Rezultat);
    }

    public Prijava IzmeniPrijavu(Prijava izmena)
    {
        Response odgovor = Posalji(Operation.IzmeniPrijavu, izmena);
        return JsonNetworkSerializer.ProcitajTip<Prijava>(odgovor.Rezultat);
    }

    public void OtkaziPrijavu(int prijavaId)
    {
        Posalji(Operation.OtkaziPrijavu, prijavaId);
    }

    // Uredno odjavljivanje sa servera (kad se zatvori aplikacija)
    public void Raskini()
    {
        if (serializer != null)
        {
            try
            {
                serializer.Posalji(new Request(Operation.Kraj, null));
            }
            catch
            {
            }
        }
        Prekini();
    }

    private void Prekini()
    {
        try
        {
            if (serializer != null)
            {
                serializer.Zatvori();
            }
            if (soket != null)
            {
                soket.Close();
            }
        }
        catch
        {
        }
        serializer = null;
        soket = null;
    }
}
