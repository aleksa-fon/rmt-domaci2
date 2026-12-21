using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Server.SystemOperations;

public class RegistrujKorisnikaSO : SystemOperationBase
{
    private RegistracijaDto podaci;
    private Gradjanin gradjanin;

    public Korisnik Rezultat { get; private set; }

    public RegistrujKorisnikaSO(RegistracijaDto podaci)
    {
        this.podaci = podaci;
    }

    protected override void Validiraj()
    {
        if (string.IsNullOrWhiteSpace(podaci.Username) || podaci.Username.Trim().Length < 3)
        {
            throw new PoslovniIzuzetak("Korisničko ime mora imati najmanje 3 karaktera.");
        }

        if (podaci.Password == null || podaci.Password.Length < 6)
        {
            throw new PoslovniIzuzetak("Šifra mora imati najmanje 6 karaktera.");
        }

        gradjanin = ProveriIdentitet(podaci.JMBG, podaci.Ime, podaci.Prezime);

        if (!EmailValidator.JeValidan(podaci.Email))
        {
            throw new PoslovniIzuzetak("E-mail adresa nije ispravna.");
        }

        if (broker.VratiKorisnika(podaci.Username.Trim()) != null)
        {
            throw new PoslovniIzuzetak("Korisničko ime je zauzeto.");
        }

        if (broker.PostojiKorisnikSaJmbg(gradjanin.JMBG))
        {
            throw new PoslovniIzuzetak("Korisnik sa ovim JMBG-om je već registrovan.");
        }
    }

    protected override void IzvrsiOperaciju()
    {
        Korisnik korisnik = new Korisnik();
        korisnik.Username = podaci.Username.Trim();
        korisnik.PasswordHash = Pravila.HesirajLozinku(podaci.Password);
        korisnik.Email = podaci.Email.Trim();
        korisnik.Gradjanin = gradjanin;

        korisnik.KorisnikId = broker.SacuvajKorisnika(korisnik);
        Rezultat = korisnik;
    }
}
