using Common.Domain;

namespace Server.SystemOperations;

// Prijava se ne briše, već se označava kao otkazana i time oslobađa mesto
public class OtkaziPrijavuSO : PrijavaSOBase
{
    private readonly int prijavaId;
    private readonly Korisnik korisnik;
    private Prijava prijava = null!;

    public OtkaziPrijavuSO(int prijavaId, Korisnik korisnik)
    {
        this.prijavaId = prijavaId;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        prijava = UcitajPrijavuKorisnika(prijavaId, korisnik);
        ProveriRokZaIzmenu(UcitajTrku(prijava.Trka.TrkaId));
    }

    protected override void IzvrsiOperaciju()
    {
        prijava.Otkazana = true;
        Repozitorijum.Izmeni(prijava);
    }
}
