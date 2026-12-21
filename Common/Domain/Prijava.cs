namespace Common.Domain;

public class Prijava
{
    public int PrijavaId { get; set; }
    public Trka Trka { get; set; }
    public Gradjanin Gradjanin { get; set; }
    public string Email { get; set; }
    public VelicinaMajice VelicinaMajice { get; set; }
    public Paket Paket { get; set; }
    public int StartniBroj { get; set; }
    public DateTime DatumPrijave { get; set; }
    public bool Otkazana { get; set; }

    // null kada se prijavljuje gost (neregistrovan korisnik)
    public int? KorisnikId { get; set; }

    // Ova dva podatka se ne čuvaju u bazi, server ih izračuna pre slanja klijentu
    public bool PlacaStartninu { get; set; }
    public StatusPrijave Status { get; set; }
}
