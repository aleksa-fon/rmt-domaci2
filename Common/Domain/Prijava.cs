using System.Data;
using System.Text.Json.Serialization;

namespace Common.Domain;

public class Prijava : IEntity
{
    public int PrijavaId { get; set; }
    public Trka Trka { get; set; } = new();
    public Gradjanin Gradjanin { get; set; } = new();
    public string Email { get; set; } = "";
    public VelicinaMajice VelicinaMajice { get; set; }
    public Paket Paket { get; set; } = Paket.Obican;
    public int StartniBroj { get; set; }
    public DateTime DatumPrijave { get; set; }
    public bool Otkazana { get; set; }
    public int? KorisnikId { get; set; }

    // Ne čuvaju se u bazi, server ih računa pre slanja klijentu
    public bool PlacaStartninu { get; set; }
    public StatusPrijave Status { get; set; }

    [JsonIgnore] public string TableName => "Prijava";
    [JsonIgnore] public string IdColumn => "PrijavaId";
    [JsonIgnore] public object IdValue => PrijavaId;

    public Dictionary<string, object?> GetValues() => new()
    {
        ["TrkaId"] = Trka.TrkaId,
        ["JMBG"] = Gradjanin.JMBG,
        ["Email"] = Email,
        ["VelicinaMajice"] = VelicinaMajice.ToString(),
        ["Paket"] = Paket.ToString(),
        ["StartniBroj"] = StartniBroj,
        ["DatumPrijave"] = DatumPrijave,
        ["Otkazana"] = Otkazana,
        ["KorisnikId"] = KorisnikId
    };

    public void Map(IDataReader reader)
    {
        PrijavaId = (int)reader["PrijavaId"];
        Trka = new Trka { TrkaId = (int)reader["TrkaId"] };
        Gradjanin = new Gradjanin { JMBG = (string)reader["JMBG"] };
        Email = (string)reader["Email"];
        VelicinaMajice = Enum.Parse<VelicinaMajice>((string)reader["VelicinaMajice"]);
        Paket = Enum.Parse<Paket>((string)reader["Paket"]);
        StartniBroj = (int)reader["StartniBroj"];
        DatumPrijave = (DateTime)reader["DatumPrijave"];
        Otkazana = (bool)reader["Otkazana"];
        KorisnikId = reader["KorisnikId"] == DBNull.Value ? null : (int)reader["KorisnikId"];
    }
}
