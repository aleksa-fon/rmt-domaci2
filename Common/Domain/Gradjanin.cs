using System.Data;
using System.Text.Json.Serialization;

namespace Common.Domain;

public class Gradjanin : IEntity
{
    public string JMBG { get; set; } = "";
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";

    [JsonIgnore] public string TableName => "Gradjanin";
    [JsonIgnore] public string IdColumn => "JMBG";
    [JsonIgnore] public object IdValue => JMBG;

    public Dictionary<string, object?> GetValues() => new()
    {
        ["JMBG"] = JMBG,
        ["Ime"] = Ime,
        ["Prezime"] = Prezime
    };

    public void Map(IDataReader reader)
    {
        JMBG = (string)reader["JMBG"];
        Ime = (string)reader["Ime"];
        Prezime = (string)reader["Prezime"];
    }

    public override string ToString() => $"{Ime} {Prezime}";
}
