using Common.Domain;
using Common.Validation;

namespace Server.SystemOperations;

public class KreirajPrijavuSO : PrijavaSOBase
{
    private readonly Prijava zahtev;
    private readonly Korisnik? korisnik;
    private Gradjanin gradjanin = null!;
    private string email = "";
    private Trka trka = null!;

    public Prijava Rezultat { get; private set; } = null!;

    // korisnik je null kada se prijavljuje gost
    public KreirajPrijavuSO(Prijava zahtev, Korisnik? korisnik)
    {
        this.zahtev = zahtev;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        if (korisnik != null)
        {
            // Prijavljeni korisnik unosi samo trku i majicu, a ostali podaci se uzimaju sa naloga
            gradjanin = UcitajGradjanina(korisnik.Gradjanin.JMBG);
            email = korisnik.Email;
        }
        else
        {
            gradjanin = ProveraIdentiteta.Proveri(Repozitorijum,
                zahtev.Gradjanin.JMBG, zahtev.Gradjanin.Ime, zahtev.Gradjanin.Prezime);

            if (!EmailValidator.JeValidan(zahtev.Email))
                throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");

            email = zahtev.Email.Trim();
        }

        if (!Enum.IsDefined(zahtev.VelicinaMajice))
            throw new PoslovniIzuzetak("Izaberite veličinu majice.");

        if (!Enum.IsDefined(zahtev.Paket))
            throw new PoslovniIzuzetak("Izaberite startni paket.");

        if (zahtev.Paket == Paket.VIP && korisnik == null)
            throw new PoslovniIzuzetak("VIP startni paket je dostupan samo registrovanim korisnicima.");

        trka = UcitajTrku(zahtev.Trka.TrkaId);
        ProveriRok(trka);
        ProveriSlobodnoMesto(trka, zahtev.Paket);
        ProveriJednuPrijavuPoDanu(gradjanin.JMBG, trka);
    }

    protected override void IzvrsiOperaciju()
    {
        var prijava = new Prijava
        {
            Trka = trka,
            Gradjanin = gradjanin,
            Email = email,
            VelicinaMajice = zahtev.VelicinaMajice,
            Paket = zahtev.Paket,
            StartniBroj = SledeciStartniBroj(trka),
            DatumPrijave = DateTime.Now,
            Otkazana = false,
            KorisnikId = korisnik?.KorisnikId
        };

        prijava.PrijavaId = (int)Repozitorijum.Dodaj(prijava);
        Rezultat = Dopuni(prijava);
    }
}
