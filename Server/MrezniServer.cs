using System.Net;
using System.Net.Sockets;

namespace Server;

public class MrezniServer
{
    private Socket osluskujuciSoket;
    private List<ClientHandler> klijenti = new List<ClientHandler>();
    private object brava = new object();

    // Forma se prijavljuje na ovaj događaj i ispisuje poruke u log
    public event Action<string> NovaPoruka;

    public bool Pokrenut
    {
        get { return osluskujuciSoket != null; }
    }

    public void Pokreni(int port)
    {
        osluskujuciSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            osluskujuciSoket.Bind(new IPEndPoint(IPAddress.Any, port));
            osluskujuciSoket.Listen(10);
        }
        catch
        {
            osluskujuciSoket.Close();
            osluskujuciSoket = null;
            throw;
        }

        // Prihvatanje klijenata radi u posebnoj niti, da forma ne bi bila blokirana
        Thread nit = new Thread(PrihvatajKlijente);
        nit.IsBackground = true;
        nit.Start();

        Javi("Server je pokrenut na portu " + port + ".");
    }

    private void PrihvatajKlijente()
    {
        try
        {
            while (true)
            {
                // Accept čeka dok se neki klijent ne poveže
                Socket klijentSoket = osluskujuciSoket.Accept();

                ClientHandler handler = new ClientHandler(klijentSoket);
                handler.Odjavljen += UkloniKlijenta;
                handler.NovaPoruka += Javi;

                lock (brava)
                {
                    klijenti.Add(handler);
                }
                Javi("Povezan klijent " + handler.Adresa + ".");

                // Svaki klijent dobija svoju nit, pa server radi sa više klijenata istovremeno
                Thread nit = new Thread(handler.Obradi);
                nit.IsBackground = true;
                nit.Start();
            }
        }
        catch (Exception)
        {
            // Accept baci izuzetak kada Zaustavi() zatvori soket. To je kraj rada servera.
        }
    }

    private void UkloniKlijenta(ClientHandler handler)
    {
        lock (brava)
        {
            klijenti.Remove(handler);
        }
        Javi("Odjavljen klijent " + handler.Adresa + ".");
    }

    public void Zaustavi()
    {
        osluskujuciSoket.Close();
        osluskujuciSoket = null;

        // Pravimo kopiju liste, jer svaki handler pri zatvaranju briše sebe iz originalne liste
        List<ClientHandler> kopija;
        lock (brava)
        {
            kopija = new List<ClientHandler>(klijenti);
        }

        foreach (ClientHandler handler in kopija)
        {
            handler.Zatvori();
        }

        Javi("Server je zaustavljen.");
    }

    private void Javi(string poruka)
    {
        if (NovaPoruka != null)
        {
            NovaPoruka(poruka);
        }
    }
}
