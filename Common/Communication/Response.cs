namespace Common.Communication;

public class Response
{
    public bool Uspesno { get; set; }
    public string? Poruka { get; set; }
    public object? Rezultat { get; set; }

    public static Response Uspeh(object? rezultat = null, string? poruka = null)
        => new() { Uspesno = true, Rezultat = rezultat, Poruka = poruka };

    public static Response Greska(string poruka)
        => new() { Uspesno = false, Poruka = poruka };
}
