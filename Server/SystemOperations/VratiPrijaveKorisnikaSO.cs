using Common.Domain;

namespace Server.SystemOperations;

// Sve aktivne prijave prijavljenog korisnika
public class VratiPrijaveKorisnikaSO : PrijavaSOBase
{
    private Korisnik korisnik;

    public List<Prijava> Rezultat { get; private set; }

    public VratiPrijaveKorisnikaSO(Korisnik korisnik)
    {
        this.korisnik = korisnik;
    }

    protected override void IzvrsiOperaciju()
    {
        Rezultat = broker.VratiAktivnePrijave(korisnik.Gradjanin.JMBG);
        foreach (Prijava prijava in Rezultat)
        {
            IzracunajStartninuIStatus(prijava);
        }
    }
}
