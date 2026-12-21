using Common.Domain;
using Common.Validation;

namespace Server.SystemOperations;

public class KreirajPrijavuSO : PrijavaSOBase
{
    private Prijava zahtev;
    private Korisnik korisnik;   // null ako se prijavljuje gost

    private Gradjanin gradjanin;
    private string email;
    private Trka trka;

    public Prijava Rezultat { get; private set; }

    public KreirajPrijavuSO(Prijava zahtev, Korisnik korisnik)
    {
        this.zahtev = zahtev;
        this.korisnik = korisnik;
    }

    protected override void Validiraj()
    {
        if (korisnik != null)
        {
            // Prijavljeni korisnik unosi samo trku, majicu i paket. Ostalo uzimamo sa naloga.
            gradjanin = korisnik.Gradjanin;
            email = korisnik.Email;
        }
        else
        {
            gradjanin = ProveriIdentitet(zahtev.Gradjanin.JMBG, zahtev.Gradjanin.Ime, zahtev.Gradjanin.Prezime);

            if (!EmailValidator.JeValidan(zahtev.Email))
            {
                throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");
            }
            email = zahtev.Email.Trim();

            if (zahtev.Paket == Paket.VIP)
            {
                throw new PoslovniIzuzetak("VIP paket je dostupan samo registrovanim korisnicima.");
            }
        }

        trka = UcitajTrku(zahtev.Trka.TrkaId);
        ProveriRok(trka);
        ProveriSlobodnoMesto(trka, zahtev.Paket);
        ProveriJednuPrijavuPoDanu(gradjanin.JMBG, trka, 0);
    }

    protected override void IzvrsiOperaciju()
    {
        Prijava prijava = new Prijava();
        prijava.Trka = trka;
        prijava.Gradjanin = gradjanin;
        prijava.Email = email;
        prijava.VelicinaMajice = zahtev.VelicinaMajice;
        prijava.Paket = zahtev.Paket;
        prijava.StartniBroj = broker.SledeciStartniBroj(trka.TrkaId);
        prijava.DatumPrijave = DateTime.Now;

        if (korisnik != null)
        {
            prijava.KorisnikId = korisnik.KorisnikId;
        }

        prijava.PrijavaId = broker.SacuvajPrijavu(prijava);
        IzracunajStartninuIStatus(prijava);
        Rezultat = prijava;
    }
}
