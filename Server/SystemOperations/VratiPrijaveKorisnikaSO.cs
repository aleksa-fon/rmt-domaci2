using Common.Domain;

namespace Server.SystemOperations;

// Sve aktivne prijave prijavljenog korisnika (i one koje je napravio kao gost, sa istim JMBG-om)
public class VratiPrijaveKorisnikaSO : PrijavaSOBase
{
    private readonly Korisnik korisnik;

    public List<Prijava> Rezultat { get; private set; } = [];

    public VratiPrijaveKorisnikaSO(Korisnik korisnik)
    {
        this.korisnik = korisnik;
    }

    protected override void IzvrsiOperaciju()
    {
        Rezultat = Repozitorijum.VratiPoUslovu<Prijava>(
                "[JMBG] = @jmbg AND [Otkazana] = 0", ("@jmbg", korisnik.Gradjanin.JMBG))
            .Select(Dopuni)
            .OrderBy(p => p.Trka.DatumVremeStarta)
            .ToList();
    }
}
