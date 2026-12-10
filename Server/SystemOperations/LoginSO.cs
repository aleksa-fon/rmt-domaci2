using Common.Domain;
using Common.Dto;
using Server.Rules;

namespace Server.SystemOperations;

public class LoginSO : SystemOperationBase
{
    private readonly LoginDto podaci;

    public Korisnik Rezultat { get; private set; } = null!;

    public LoginSO(LoginDto podaci)
    {
        this.podaci = podaci;
    }

    protected override void Validiraj()
    {
        if (string.IsNullOrWhiteSpace(podaci.Username) || string.IsNullOrEmpty(podaci.Password))
            throw new PoslovniIzuzetak("Unesite korisničko ime i šifru.");
    }

    protected override void IzvrsiOperaciju()
    {
        Korisnik? korisnik = Repozitorijum.VratiPoUslovu<Korisnik>(
            "[Username] = @username", ("@username", podaci.Username.Trim())).FirstOrDefault();

        // Ista poruka u oba slučaja, da se ne otkrije koja korisnička imena postoje
        if (korisnik == null || !LozinkaHasher.Proveri(podaci.Password, korisnik.PasswordHash))
            throw new PoslovniIzuzetak("Pogrešno korisničko ime ili šifra.");

        korisnik.Gradjanin = Repozitorijum.VratiPoId<Gradjanin>(korisnik.Gradjanin.JMBG)!;
        Rezultat = korisnik;
    }
}
