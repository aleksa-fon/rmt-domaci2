using Common.Domain;
using Common.Dto;

namespace Server.SystemOperations;

public class LoginSO : SystemOperationBase
{
    private LoginDto podaci;

    public Korisnik Rezultat { get; private set; }

    public LoginSO(LoginDto podaci)
    {
        this.podaci = podaci;
    }

    protected override void Validiraj()
    {
        if (string.IsNullOrWhiteSpace(podaci.Username) || string.IsNullOrEmpty(podaci.Password))
        {
            throw new PoslovniIzuzetak("Unesite korisničko ime i šifru.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        Korisnik korisnik = broker.VratiKorisnika(podaci.Username.Trim());

        // Poredimo hash unete šifre sa hash-om iz baze
        if (korisnik == null || korisnik.PasswordHash != Pravila.HesirajLozinku(podaci.Password))
        {
            throw new PoslovniIzuzetak("Pogrešno korisničko ime ili šifra.");
        }

        Rezultat = korisnik;
    }
}
