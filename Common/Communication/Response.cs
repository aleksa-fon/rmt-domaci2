namespace Common.Communication;

// Odgovor servera: da li je uspelo, poruka i rezultat (npr. lista trka)
public class Response
{
    public bool Uspesno { get; set; }
    public string Poruka { get; set; }
    public object Rezultat { get; set; }

    public static Response Uspeh(object rezultat, string poruka = null)
    {
        Response odgovor = new Response();
        odgovor.Uspesno = true;
        odgovor.Rezultat = rezultat;
        odgovor.Poruka = poruka;
        return odgovor;
    }

    public static Response Greska(string poruka)
    {
        Response odgovor = new Response();
        odgovor.Uspesno = false;
        odgovor.Poruka = poruka;
        return odgovor;
    }
}
