using Common.Domain;
using Common.Dto;
using Common.Validation;
using Server.Rules;

namespace Server.SystemOperations;

public class RegistrujKorisnikaSO : SystemOperationBase
{
    private readonly RegistracijaDto podaci;
    private Gradjanin gradjanin = null!;

    public Korisnik Rezultat { get; private set; } = null!;

    public RegistrujKorisnikaSO(RegistracijaDto podaci)
    {
        this.podaci = podaci;
    }

    protected override void Validiraj()
    {
        string username = podaci.Username?.Trim() ?? "";
        if (username.Length < 3 || username.Length > 50)
            throw new PoslovniIzuzetak("Korisničko ime mora imati između 3 i 50 karaktera.");

        if (string.IsNullOrEmpty(podaci.Password) || podaci.Password.Length < 6)
            throw new PoslovniIzuzetak("Šifra mora imati najmanje 6 karaktera.");

        gradjanin = ProveraIdentiteta.Proveri(Repozitorijum, podaci.JMBG, podaci.Ime, podaci.Prezime);

        if (!EmailValidator.JeValidan(podaci.Email))
            throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");

        if (Repozitorijum.VratiPoUslovu<Korisnik>("[Username] = @username", ("@username", username)).Count > 0)
            throw new PoslovniIzuzetak("Korisničko ime je zauzeto.");

        if (Repozitorijum.VratiPoUslovu<Korisnik>("[JMBG] = @jmbg", ("@jmbg", gradjanin.JMBG)).Count > 0)
            throw new PoslovniIzuzetak("Korisnik sa ovim JMBG-om je već registrovan.");
    }

    protected override void IzvrsiOperaciju()
    {
        var korisnik = new Korisnik
        {
            Username = podaci.Username.Trim(),
            PasswordHash = LozinkaHasher.Hesiraj(podaci.Password),
            Gradjanin = gradjanin,
            Email = podaci.Email.Trim()
        };

        korisnik.KorisnikId = (int)Repozitorijum.Dodaj(korisnik);
        Rezultat = korisnik;
    }
}
