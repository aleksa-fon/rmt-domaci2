using Common.Domain;

namespace Server.SystemOperations;

public class OtkaziPrijavuSO : PrijavaSOBase
{
    private int prijavaId;
    private Korisnik korisnik;

    public OtkaziPrijavuSO(int prijavaId, Korisnik korisnik)
    {
        this.prijavaId = prijavaId;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        Prijava prijava = UcitajPrijavuKorisnika(prijavaId, korisnik);

        if (!Pravila.PrijaveOtvorene(prijava.Trka))
        {
            throw new PoslovniIzuzetak("Prijava se može otkazati najkasnije 48h pre starta.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        // Prijava ostaje u bazi kao otkazana, a mesto se oslobađa
        broker.OtkaziPrijavu(prijavaId);
    }
}
