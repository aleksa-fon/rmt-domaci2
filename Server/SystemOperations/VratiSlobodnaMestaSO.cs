using Common.Domain;
using Common.Dto;
using Server.Rules;

namespace Server.SystemOperations;

public class VratiSlobodnaMestaSO : SystemOperationBase
{
    public List<SlobodnaMestaDto> Rezultat { get; private set; } = [];

    protected override void IzvrsiOperaciju()
    {
        DateTime sada = DateTime.Now;
        List<Prijava> aktivne = Repozitorijum.VratiPoUslovu<Prijava>("[Otkazana] = 0");

        Rezultat = Repozitorijum.VratiSve<Trka>()
            .OrderBy(t => t.DatumVremeStarta)
            .Select(t => new SlobodnaMestaDto
            {
                Trka = t,
                SlobodnaMesta = t.BrojMesta - BrojZauzetih(aktivne, t, Paket.Obican),
                SlobodnaVipMesta = t.BrojVipMesta - BrojZauzetih(aktivne, t, Paket.VIP),
                PrijaveOtvorene = PravilaTrke.PrijaveOtvorene(t, sada)
            })
            .ToList();
    }

    private static int BrojZauzetih(List<Prijava> prijave, Trka trka, Paket paket)
        => prijave.Count(p => p.Trka.TrkaId == trka.TrkaId && p.Paket == paket);
}
