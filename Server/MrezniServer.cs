using System.Net;
using System.Net.Sockets;

namespace Server;

public class MrezniServer
{
    private Socket? osluskujuciSoket;
    private readonly List<ClientHandler> klijenti = [];
    private readonly object brava = new();

    public bool Pokrenut => osluskujuciSoket != null;

    // Observer: forma se pretplaćuje i prikazuje poruke u logu
    public event Action<string>? NovaPoruka;

    public void Pokreni(int port)
    {
        var soket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            soket.Bind(new IPEndPoint(IPAddress.Any, port));
            soket.Listen(10);
        }
        catch
        {
            soket.Close();
            throw;
        }

        osluskujuciSoket = soket;
        new Thread(() => PrihvatajKlijente(soket)) { IsBackground = true }.Start();
        NovaPoruka?.Invoke($"Server je pokrenut na portu {port}.");
    }

    private void PrihvatajKlijente(Socket soket)
    {
        try
        {
            while (true)
            {
                Socket klijentSoket = soket.Accept();
                var handler = new ClientHandler(klijentSoket);
                handler.Odjavljen += UkloniKlijenta;
                handler.NovaPoruka += poruka => NovaPoruka?.Invoke(poruka);

                lock (brava) klijenti.Add(handler);
                NovaPoruka?.Invoke($"Povezan klijent {handler.Adresa}.");

                new Thread(handler.Obradi) { IsBackground = true }.Start();
            }
        }
        catch (SocketException)
        {
            // Accept puca kada Zaustavi() zatvori osluškujući soket
        }
        catch (ObjectDisposedException)
        {
        }
    }

    private void UkloniKlijenta(ClientHandler handler)
    {
        lock (brava) klijenti.Remove(handler);
        NovaPoruka?.Invoke($"Odjavljen klijent {handler.Adresa}.");
    }

    public void Zaustavi()
    {
        osluskujuciSoket?.Close();
        osluskujuciSoket = null;

        // Kopija, jer handler.Zatvori() preko događaja briše handler iz liste
        List<ClientHandler> kopija;
        lock (brava) kopija = [.. klijenti];

        foreach (var handler in kopija)
            handler.Zatvori();

        NovaPoruka?.Invoke("Server je zaustavljen.");
    }
}
