using Common.Domain;

namespace Client;

// Tekstovi za prikaz enum vrednosti korisniku
public static class Prikaz
{
    public static string NazivPaketa(Paket paket) => paket == Paket.VIP ? "VIP" : "Običan";

    public static string NazivStatusa(StatusPrijave status) => status switch
    {
        StatusPrijave.UObradi => "U obradi",
        StatusPrijave.Zakljucana => "Zaključana",
        StatusPrijave.Zavrsena => "Završena",
        _ => status.ToString()
    };
}
