using Common.Domain;
using Server.Rules;

namespace Server.SystemOperations;

// Zajedničke provere za sve operacije nad prijavama (kreiranje, izmena, otkazivanje, pregled)
public abstract class PrijavaSOBase : SystemOperationBase
{
    private readonly IPraviloStartnine praviloStartnine;

    protected PrijavaSOBase() : this(new PraviloStartninePoStarosti()) { }

    protected PrijavaSOBase(IPraviloStartnine praviloStartnine)
    {
        this.praviloStartnine = praviloStartnine;
    }

    protected Trka UcitajTrku(int trkaId)
        => Repozitorijum.VratiPoId<Trka>(trkaId)
           ?? throw new PoslovniIzuzetak("Izabrana trka ne postoji.");

    protected Gradjanin UcitajGradjanina(string jmbg)
        => Repozitorijum.VratiPoId<Gradjanin>(jmbg)
           ?? throw new PoslovniIzuzetak("Građanin sa unetim JMBG-om ne postoji u bazi građana.");

    protected static void ProveriRok(Trka trka)
    {
        if (!PravilaTrke.PrijaveOtvorene(trka, DateTime.Now))
            throw new PoslovniIzuzetak(
                $"Prijave za trku \"{trka.Naziv}\" su zatvorene (rok je 48h pre starta).");
    }

    protected static void ProveriRokZaIzmenu(Trka trka)
    {
        if (!PravilaTrke.PrijaveOtvorene(trka, DateTime.Now))
            throw new PoslovniIzuzetak(
                $"Prijava za trku \"{trka.Naziv}\" se može izmeniti ili otkazati najkasnije 48h pre starta.");
    }

    // Korisnik sme da menja samo svoje aktivne prijave
    protected Prijava UcitajPrijavuKorisnika(int prijavaId, Korisnik korisnik)
    {
        Prijava prijava = Repozitorijum.VratiPoId<Prijava>(prijavaId)
            ?? throw new PoslovniIzuzetak("Prijava ne postoji.");

        if (prijava.Gradjanin.JMBG != korisnik.Gradjanin.JMBG)
            throw new PoslovniIzuzetak("Prijava ne pripada prijavljenom korisniku.");

        if (prijava.Otkazana)
            throw new PoslovniIzuzetak("Prijava je već otkazana.");

        return prijava;
    }

    protected void ProveriSlobodnoMesto(Trka trka, Paket paket)
    {
        int zauzeto = Repozitorijum.VratiPoUslovu<Prijava>(
            "[TrkaId] = @trka AND [Paket] = @paket AND [Otkazana] = 0",
            ("@trka", trka.TrkaId), ("@paket", paket.ToString())).Count;

        int kapacitet = paket == Paket.VIP ? trka.BrojVipMesta : trka.BrojMesta;

        if (zauzeto >= kapacitet)
            throw new PoslovniIzuzetak(paket == Paket.VIP
                ? $"Nema slobodnih VIP mesta za trku \"{trka.Naziv}\"."
                : $"Nema slobodnih mesta za trku \"{trka.Naziv}\".");
    }

    // Polumaraton i trka na 10 km su istog dana, pa je dozvoljena prijava samo za jednu od njih
    protected void ProveriJednuPrijavuPoDanu(string jmbg, Trka trka, int? osimPrijave = null)
    {
        List<Prijava> aktivne = Repozitorijum.VratiPoUslovu<Prijava>(
            "[JMBG] = @jmbg AND [Otkazana] = 0", ("@jmbg", jmbg));

        foreach (Prijava postojeca in aktivne)
        {
            if (postojeca.PrijavaId == osimPrijave)
                continue;

            Trka postojecaTrka = UcitajTrku(postojeca.Trka.TrkaId);
            if (postojecaTrka.DatumVremeStarta.Date == trka.DatumVremeStarta.Date)
                throw new PoslovniIzuzetak(
                    $"Već postoji prijava za trku \"{postojecaTrka.Naziv}\" istog dana. " +
                    "Dozvoljena je jedna prijava po danu.");
        }
    }

    // Startni brojevi se ne koriste ponovo, ni posle otkazivanja
    protected int SledeciStartniBroj(Trka trka)
    {
        List<Prijava> prijave = Repozitorijum.VratiPoUslovu<Prijava>(
            "[TrkaId] = @trka", ("@trka", trka.TrkaId));

        return prijave.Count == 0 ? 1 : prijave.Max(p => p.StartniBroj) + 1;
    }

    // Popunjava podatke koji se ne čuvaju u tabeli Prijava, pre slanja klijentu
    protected Prijava Dopuni(Prijava prijava)
    {
        prijava.Trka = UcitajTrku(prijava.Trka.TrkaId);
        prijava.Gradjanin = UcitajGradjanina(prijava.Gradjanin.JMBG);
        prijava.PlacaStartninu = praviloStartnine.PlacaStartninu(prijava.Gradjanin, prijava.Trka);
        prijava.Status = PravilaTrke.OdrediStatus(prijava.Trka, DateTime.Now);
        return prijava;
    }
}
