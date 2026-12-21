namespace Common.Communication;

// Nazivi opcija menija
public static class Opcije
{
    public const string SlobodnaMesta = "Pregled slobodnih mesta";
    public const string PrijavaNaTrku = "Prijava na trku";
    public const string PregledPrijava = "Pregled prijava";
    public const string Registracija = "Registracija";
    public const string Login = "Prijavljivanje na sistem";
    public const string MojePrijave = "Moje prijave";
    public const string Logout = "Odjavljivanje";

    // Opcije koje server šalje klijentu odmah po povezivanju
    public static List<string> ZaGosta()
    {
        List<string> opcije = new List<string>();
        opcije.Add(SlobodnaMesta);
        opcije.Add(PrijavaNaTrku);
        opcije.Add(PregledPrijava);
        opcije.Add(Registracija);
        opcije.Add(Login);
        return opcije;
    }

    // Opcije za korisnika koji se prijavio na sistem
    public static List<string> ZaKorisnika()
    {
        List<string> opcije = new List<string>();
        opcije.Add(SlobodnaMesta);
        opcije.Add(PrijavaNaTrku);
        opcije.Add(MojePrijave);
        opcije.Add(Logout);
        return opcije;
    }
}
