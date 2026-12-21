using Common.Domain;

namespace Server.SystemOperations;

// Izmena trke i/ili veličine majice. Važe ista pravila kao kod prijave.
public class IzmeniPrijavuSO : PrijavaSOBase
{
    private Prijava izmena;
    private Korisnik korisnik;

    private Prijava postojeca;
    private Trka novaTrka;

    public Prijava Rezultat { get; private set; }

    public IzmeniPrijavuSO(Prijava izmena, Korisnik korisnik)
    {
        this.izmena = izmena;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        postojeca = UcitajPrijavuKorisnika(izmena.PrijavaId, korisnik);

        // Prijava se može menjati najkasnije 48h pre starta trke na koju je prijavljen
        if (!Pravila.PrijaveOtvorene(postojeca.Trka))
        {
            throw new PoslovniIzuzetak("Prijava se može izmeniti najkasnije 48h pre starta.");
        }

        novaTrka = UcitajTrku(izmena.Trka.TrkaId);

        if (novaTrka.TrkaId != postojeca.Trka.TrkaId)
        {
            // Za novu trku važe ista pravila kao kod nove prijave
            ProveriRok(novaTrka);
            ProveriSlobodnoMesto(novaTrka, postojeca.Paket);
            ProveriJednuPrijavuPoDanu(postojeca.Gradjanin.JMBG, novaTrka, postojeca.PrijavaId);
        }
        else if (izmena.VelicinaMajice == postojeca.VelicinaMajice)
        {
            throw new PoslovniIzuzetak("Niste izmenili nijedan podatak.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        if (novaTrka.TrkaId != postojeca.Trka.TrkaId)
        {
            // Na novoj trci prijava dobija novi startni broj
            postojeca.Trka = novaTrka;
            postojeca.StartniBroj = broker.SledeciStartniBroj(novaTrka.TrkaId);
        }

        postojeca.VelicinaMajice = izmena.VelicinaMajice;
        broker.IzmeniPrijavu(postojeca);

        IzracunajStartninuIStatus(postojeca);
        Rezultat = postojeca;
    }
}
