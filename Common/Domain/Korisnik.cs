using System.Text.Json.Serialization;

namespace Common.Domain;

public class Korisnik
{
    public int KorisnikId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public Gradjanin Gradjanin { get; set; }

    // [JsonIgnore] znači da se ovo polje ne šalje preko mreže,
    // pa hash šifre nikad ne stiže do klijenta.
    [JsonIgnore]
    public string PasswordHash { get; set; }
}
