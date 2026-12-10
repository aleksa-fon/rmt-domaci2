namespace Common.Communication;

// Opcije koje server šalje klijentu, a klijent od njih pravi meni
public static class Opcije
{
    public const string SlobodnaMesta = "Pregled slobodnih mesta";
    public const string PrijavaNaTrku = "Prijava na trku";
    public const string PregledPrijava = "Pregled prijava";
    public const string Registracija = "Registracija";
    public const string Login = "Prijavljivanje na sistem";
    public const string MojePrijave = "Moje prijave";
    public const string Logout = "Odjavljivanje";

    public static List<string> ZaGosta() =>
        [SlobodnaMesta, PrijavaNaTrku, PregledPrijava, Registracija, Login];

    public static List<string> ZaKorisnika() =>
        [SlobodnaMesta, PrijavaNaTrku, MojePrijave, Logout];
}
