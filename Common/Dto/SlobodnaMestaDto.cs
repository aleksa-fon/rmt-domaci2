using Common.Domain;

namespace Common.Dto;

public class SlobodnaMestaDto
{
    public Trka Trka { get; set; }
    public int SlobodnaMesta { get; set; }
    public int SlobodnaVipMesta { get; set; }
    public bool PrijaveOtvorene { get; set; }

    // Ovako se prikazuje u ComboBox-u
    public override string ToString()
    {
        return Trka.Naziv + " (" + Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm") + ")";
    }
}
