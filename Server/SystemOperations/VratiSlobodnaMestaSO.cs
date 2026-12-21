using Common.Domain;
using Common.Dto;

namespace Server.SystemOperations;

public class VratiSlobodnaMestaSO : SystemOperationBase
{
    public List<SlobodnaMestaDto> Rezultat { get; private set; }

    protected override void IzvrsiOperaciju()
    {
        Rezultat = new List<SlobodnaMestaDto>();

        foreach (Trka trka in broker.VratiTrke())
        {
            SlobodnaMestaDto mesta = new SlobodnaMestaDto();
            mesta.Trka = trka;
            mesta.SlobodnaMesta = trka.BrojMesta - broker.BrojAktivnihPrijava(trka.TrkaId, Paket.Obican);
            mesta.SlobodnaVipMesta = trka.BrojVipMesta - broker.BrojAktivnihPrijava(trka.TrkaId, Paket.VIP);
            mesta.PrijaveOtvorene = Pravila.PrijaveOtvorene(trka);
            Rezultat.Add(mesta);
        }
    }
}
