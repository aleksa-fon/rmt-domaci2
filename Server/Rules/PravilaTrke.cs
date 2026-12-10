using Common.Domain;

namespace Server.Rules;

public static class PravilaTrke
{
    // Prijave, izmene i otkazivanja se zatvaraju 48h pre starta trke
    public static readonly TimeSpan RokPrijava = TimeSpan.FromHours(48);

    public static bool PrijaveOtvorene(Trka trka, DateTime sada)
        => sada < trka.DatumVremeStarta - RokPrijava;

    public static StatusPrijave OdrediStatus(Trka trka, DateTime sada)
    {
        if (sada >= trka.DatumVremeStarta)
            return StatusPrijave.Zavrsena;

        return PrijaveOtvorene(trka, sada) ? StatusPrijave.UObradi : StatusPrijave.Zakljucana;
    }
}
