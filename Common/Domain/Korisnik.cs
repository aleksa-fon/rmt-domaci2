using System.Data;
using System.Text.Json.Serialization;

namespace Common.Domain;

public class Korisnik : IEntity
{
    public int KorisnikId { get; set; }
    public string Username { get; set; } = "";
    public Gradjanin Gradjanin { get; set; } = new();
    public string Email { get; set; } = "";

    // Hash nikad ne ide ka klijentu
    [JsonIgnore] public string PasswordHash { get; set; } = "";

    [JsonIgnore] public string TableName => "Korisnik";
    [JsonIgnore] public string IdColumn => "KorisnikId";
    [JsonIgnore] public object IdValue => KorisnikId;

    public Dictionary<string, object?> GetValues() => new()
    {
        ["Username"] = Username,
        ["PasswordHash"] = PasswordHash,
        ["JMBG"] = Gradjanin.JMBG,
        ["Email"] = Email
    };

    public void Map(IDataReader reader)
    {
        KorisnikId = (int)reader["KorisnikId"];
        Username = (string)reader["Username"];
        PasswordHash = (string)reader["PasswordHash"];
        Gradjanin = new Gradjanin { JMBG = (string)reader["JMBG"] };
        Email = (string)reader["Email"];
    }

    public override string ToString() => Username;
}
