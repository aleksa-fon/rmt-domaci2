using System.Net.Sockets;
using Common.Communication;

namespace Client;

// Singleton: cela klijentska aplikacija koristi jednu konekciju ka serveru
public sealed class Communication
{
    private static readonly Lazy<Communication> instanca = new(() => new Communication());
    public static Communication Instanca => instanca.Value;

    private Socket? soket;
    private JsonNetworkSerializer? serializer;

    private Communication() { }

    public bool Povezan => serializer != null;

    // Vraća poruku dobrodošlice sa opcijama
    public Response Povezi()
    {
        if (Povezan)
            Raskini();

        var noviSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            noviSoket.Connect(Konfiguracija.Adresa, Konfiguracija.Port);
            soket = noviSoket;
            serializer = new JsonNetworkSerializer(noviSoket);
            return serializer.Primi<Response>();
        }
        catch (Exception ex) when (ex is SocketException or IOException)
        {
            Prekini();
            noviSoket.Close();
            throw new KomunikacijaIzuzetak("Server nije dostupan. Proverite da li je pokrenut.");
        }
    }

    public Response PosaljiZahtev(Request zahtev)
    {
        if (serializer == null)
            throw new KomunikacijaIzuzetak("Niste povezani na server.");

        try
        {
            serializer.Posalji(zahtev);
            return serializer.Primi<Response>();
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            Prekini();
            throw new KomunikacijaIzuzetak("Veza sa serverom je prekinuta.");
        }
    }

    // Uredno odjavljivanje: server dobija Kraj i zatvara svoju stranu
    public void Raskini()
    {
        if (serializer != null)
        {
            try { serializer.Posalji(new Request(Operation.Kraj)); } catch { }
        }
        Prekini();
    }

    private void Prekini()
    {
        try { serializer?.Zatvori(); } catch { }
        try { soket?.Close(); } catch { }
        serializer = null;
        soket = null;
    }
}
