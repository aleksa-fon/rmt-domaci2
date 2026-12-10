using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Server.SystemOperations;

// Prijave na osnovu JMBG-a i e-mail adrese (korisnik koji nije registrovan)
public class VratiPrijaveSO : PrijavaSOBase
{
    private readonly PretragaPrijavaDto pretraga;

    public List<Prijava> Rezultat { get; private set; } = [];

    public VratiPrijaveSO(PretragaPrijavaDto pretraga)
    {
        this.pretraga = pretraga;
    }

    protected override void Validiraj()
    {
        if (!JmbgValidator.JeValidan(pretraga.JMBG))
            throw new PoslovniIzuzetak("JMBG nije ispravan.");

        if (!EmailValidator.JeValidan(pretraga.Email))
            throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");
    }

    protected override void IzvrsiOperaciju()
    {
        Rezultat = Repozitorijum.VratiPoUslovu<Prijava>(
                "[JMBG] = @jmbg AND [Email] = @email AND [Otkazana] = 0",
                ("@jmbg", pretraga.JMBG.Trim()), ("@email", pretraga.Email.Trim()))
            .Select(Dopuni)
            .OrderBy(p => p.Trka.DatumVremeStarta)
            .ToList();
    }
}
