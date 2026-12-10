using Common.Domain;

namespace Common.Dto;

// Posle prijave server šalje podatke o korisniku i nove opcije menija
public class LoginRezultatDto
{
    public Korisnik Korisnik { get; set; } = new();
    public List<string> Opcije { get; set; } = [];
}
