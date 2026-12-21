namespace Common.Domain;

public class Trka
{
    public int TrkaId { get; set; }
    public string Naziv { get; set; }
    public decimal DuzinaKm { get; set; }
    public DateTime DatumVremeStarta { get; set; }
    public int BrojMesta { get; set; }
    public int BrojVipMesta { get; set; }

    public override string ToString()
    {
        return Naziv;
    }
}
