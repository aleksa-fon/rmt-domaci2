using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Server.SystemOperations;

// Pregled prijava na osnovu JMBG-a i e-mail adrese (za neregistrovane korisnike)
public class VratiPrijaveSO : PrijavaSOBase
{
    private PretragaPrijavaDto pretraga;

    public List<Prijava> Rezultat { get; private set; }

    public VratiPrijaveSO(PretragaPrijavaDto pretraga)
    {
        this.pretraga = pretraga;
    }

    protected override void Validiraj()
    {
        if (!JmbgValidator.JeValidan(pretraga.JMBG))
        {
            throw new PoslovniIzuzetak("JMBG nije ispravan.");
        }
        if (!EmailValidator.JeValidan(pretraga.Email))
        {
            throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        Rezultat = broker.VratiAktivnePrijave(pretraga.JMBG.Trim(), pretraga.Email.Trim());
        foreach (Prijava prijava in Rezultat)
        {
            IzracunajStartninuIStatus(prijava);
        }
    }
}
