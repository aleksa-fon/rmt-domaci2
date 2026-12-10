using Common.Domain;

namespace Server.SystemOperations;

// Menja se trka i/ili veličina majice. Važe ista pravila kao kod prijave.
public class IzmeniPrijavuSO : PrijavaSOBase
{
    private readonly Prijava izmena;
    private readonly Korisnik korisnik;
    private Prijava postojeca = null!;
    private Trka novaTrka = null!;
    private bool promenjenaTrka;

    public Prijava Rezultat { get; private set; } = null!;

    public IzmeniPrijavuSO(Prijava izmena, Korisnik korisnik)
    {
        this.izmena = izmena;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        postojeca = UcitajPrijavuKorisnika(izmena.PrijavaId, korisnik);

        if (!Enum.IsDefined(izmena.VelicinaMajice))
            throw new PoslovniIzuzetak("Izaberite veličinu majice.");

        Trka staraTrka = UcitajTrku(postojeca.Trka.TrkaId);
        ProveriRokZaIzmenu(staraTrka);

        novaTrka = UcitajTrku(izmena.Trka.TrkaId);
        promenjenaTrka = novaTrka.TrkaId != staraTrka.TrkaId;

        if (promenjenaTrka)
        {
            ProveriRok(novaTrka);
            ProveriSlobodnoMesto(novaTrka, postojeca.Paket);
            ProveriJednuPrijavuPoDanu(postojeca.Gradjanin.JMBG, novaTrka, osimPrijave: postojeca.PrijavaId);
        }
        else if (izmena.VelicinaMajice == postojeca.VelicinaMajice)
        {
            throw new PoslovniIzuzetak("Niste izmenili nijedan podatak.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        if (promenjenaTrka)
        {
            postojeca.Trka = novaTrka;
            postojeca.StartniBroj = SledeciStartniBroj(novaTrka);
        }

        postojeca.VelicinaMajice = izmena.VelicinaMajice;
        Repozitorijum.Izmeni(postojeca);
        Rezultat = Dopuni(postojeca);
    }
}
