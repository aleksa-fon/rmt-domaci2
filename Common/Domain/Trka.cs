using System.Data;
using System.Text.Json.Serialization;

namespace Common.Domain;

public class Trka : IEntity
{
    public int TrkaId { get; set; }
    public string Naziv { get; set; } = "";
    public decimal DuzinaKm { get; set; }
    public DateTime DatumVremeStarta { get; set; }
    public int BrojMesta { get; set; }
    public int BrojVipMesta { get; set; }

    [JsonIgnore] public string TableName => "Trka";
    [JsonIgnore] public string IdColumn => "TrkaId";
    [JsonIgnore] public object IdValue => TrkaId;

    public Dictionary<string, object?> GetValues() => new()
    {
        ["Naziv"] = Naziv,
        ["DuzinaKm"] = DuzinaKm,
        ["DatumVremeStarta"] = DatumVremeStarta,
        ["BrojMesta"] = BrojMesta,
        ["BrojVipMesta"] = BrojVipMesta
    };

    public void Map(IDataReader reader)
    {
        TrkaId = (int)reader["TrkaId"];
        Naziv = (string)reader["Naziv"];
        DuzinaKm = (decimal)reader["DuzinaKm"];
        DatumVremeStarta = (DateTime)reader["DatumVremeStarta"];
        BrojMesta = (int)reader["BrojMesta"];
        BrojVipMesta = (int)reader["BrojVipMesta"];
    }

    public override string ToString() => Naziv;
}
