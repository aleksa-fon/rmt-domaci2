using Common.Domain;

namespace Server.SystemOperations;

// Provere koje koristi više operacija nad prijavama (kreiranje, izmena, otkazivanje...)
public abstract class PrijavaSOBase : SystemOperationBase
{
    protected Trka UcitajTrku(int trkaId)
    {
        Trka trka = broker.VratiTrku(trkaId);
        if (trka == null)
        {
            throw new PoslovniIzuzetak("Izabrana trka ne postoji.");
        }
        return trka;
    }

    protected void ProveriRok(Trka trka)
    {
        if (!Pravila.PrijaveOtvorene(trka))
        {
            throw new PoslovniIzuzetak("Prijave za trku \"" + trka.Naziv + "\" su zatvorene (rok je 48h pre starta).");
        }
    }

    protected void ProveriSlobodnoMesto(Trka trka, Paket paket)
    {
        int zauzeto = broker.BrojAktivnihPrijava(trka.TrkaId, paket);

        if (paket == Paket.VIP && zauzeto >= trka.BrojVipMesta)
        {
            throw new PoslovniIzuzetak("Nema slobodnih VIP mesta za trku \"" + trka.Naziv + "\".");
        }
        if (paket == Paket.Obican && zauzeto >= trka.BrojMesta)
        {
            throw new PoslovniIzuzetak("Nema slobodnih mesta za trku \"" + trka.Naziv + "\".");
        }
    }

    // Polumaraton i trka na 10 km su istog dana, pa se može prijaviti samo za jednu od njih.
    // preskociPrijavuId se koristi kod izmene: prijava koja se menja se ne računa.
    protected void ProveriJednuPrijavuPoDanu(string jmbg, Trka trka, int preskociPrijavuId)
    {
        List<Prijava> postojece = broker.VratiAktivnePrijave(jmbg);

        foreach (Prijava postojeca in postojece)
        {
            if (postojeca.PrijavaId == preskociPrijavuId)
            {
                continue;
            }

            if (postojeca.Trka.DatumVremeStarta.Date == trka.DatumVremeStarta.Date)
            {
                throw new PoslovniIzuzetak("Već postoji prijava za trku \"" + postojeca.Trka.Naziv +
                                           "\" istog dana. Dozvoljena je jedna prijava po danu.");
            }
        }
    }

    // Korisnik sme da menja i otkazuje samo svoje prijave
    protected Prijava UcitajPrijavuKorisnika(int prijavaId, Korisnik korisnik)
    {
        Prijava prijava = broker.VratiPrijavu(prijavaId);
        if (prijava == null || prijava.Otkazana)
        {
            throw new PoslovniIzuzetak("Prijava ne postoji ili je već otkazana.");
        }
        if (prijava.Gradjanin.JMBG != korisnik.Gradjanin.JMBG)
        {
            throw new PoslovniIzuzetak("Prijava ne pripada prijavljenom korisniku.");
        }
        return prijava;
    }

    // Startnina i status se ne čuvaju u bazi, već se računaju pre slanja klijentu
    protected void IzracunajStartninuIStatus(Prijava prijava)
    {
        prijava.PlacaStartninu = Pravila.PlacaStartninu(prijava.Gradjanin.JMBG, prijava.Trka);
        prijava.Status = Pravila.OdrediStatus(prijava.Trka);
    }
}
