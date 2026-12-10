using Common.Domain;
using Common.Validation;
using Server.Repository;

namespace Server.SystemOperations;

// Proverava da li uneti JMBG postoji u bazi građana i da li se ime i prezime poklapaju sa njim
public static class ProveraIdentiteta
{
    public static Gradjanin Proveri(GenericRepository repozitorijum, string? jmbg, string? ime, string? prezime)
    {
        if (string.IsNullOrWhiteSpace(ime) || string.IsNullOrWhiteSpace(prezime))
            throw new PoslovniIzuzetak("Ime i prezime su obavezni.");

        if (!JmbgValidator.JeValidan(jmbg))
            throw new PoslovniIzuzetak("JMBG nije ispravan.");

        Gradjanin gradjanin = repozitorijum.VratiPoId<Gradjanin>(jmbg!)
            ?? throw new PoslovniIzuzetak("Građanin sa unetim JMBG-om ne postoji u bazi građana.");

        if (!Isto(gradjanin.Ime, ime) || !Isto(gradjanin.Prezime, prezime))
            throw new PoslovniIzuzetak("Ime i prezime se ne poklapaju sa unetim JMBG-om.");

        return gradjanin;
    }

    private static bool Isto(string a, string b)
        => string.Equals(a.Trim(), b.Trim(), StringComparison.CurrentCultureIgnoreCase);
}
