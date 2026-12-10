using Common.Domain;

namespace Common.Dto;

public class SlobodnaMestaDto
{
    public Trka Trka { get; set; } = new();
    public int SlobodnaMesta { get; set; }
    public int SlobodnaVipMesta { get; set; }
    public bool PrijaveOtvorene { get; set; }

    public override string ToString() => $"{Trka.Naziv} ({Trka.DatumVremeStarta:dd.MM.yyyy. HH:mm})";
}
