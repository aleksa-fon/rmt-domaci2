using Common.Domain;

namespace Client;

// Tekstovi koje vidi korisnik
public static class Prikaz
{
    public static string NazivPaketa(Paket paket)
    {
        if (paket == Paket.VIP)
        {
            return "VIP";
        }
        return "Običan";
    }

    public static string NazivStatusa(StatusPrijave status)
    {
        switch (status)
        {
            case StatusPrijave.UObradi:
                return "U obradi";
            case StatusPrijave.Zakljucana:
                return "Zaključana";
            default:
                return "Završena";
        }
    }
}
