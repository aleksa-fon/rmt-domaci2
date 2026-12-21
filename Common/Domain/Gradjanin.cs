namespace Common.Domain;

public class Gradjanin
{
    public string JMBG { get; set; }
    public string Ime { get; set; }
    public string Prezime { get; set; }

    public override string ToString()
    {
        return Ime + " " + Prezime;
    }
}
