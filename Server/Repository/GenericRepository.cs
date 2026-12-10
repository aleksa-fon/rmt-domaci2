using Common.Domain;
using Microsoft.Data.SqlClient;

namespace Server.Repository;

// Generic Repository / Broker: jedan repozitorijum za sve entitete.
// SQL se pravi iz metapodataka koje daje IEntity, a vrednosti idu kao parametri (nema SQL injection-a).
public class GenericRepository
{
    private readonly SqlConnection konekcija;
    private readonly SqlTransaction transakcija;

    public GenericRepository(SqlConnection konekcija, SqlTransaction transakcija)
    {
        this.konekcija = konekcija;
        this.transakcija = transakcija;
    }

    public List<T> VratiSve<T>() where T : class, IEntity, new()
        => VratiPoUslovu<T>(null);

    // uslov npr. "[JMBG] = @jmbg AND [Otkazana] = 0", parametri npr. ("@jmbg", "0101...")
    public List<T> VratiPoUslovu<T>(string? uslov, params (string Naziv, object? Vrednost)[] parametri)
        where T : class, IEntity, new()
    {
        string upit = $"SELECT * FROM [{new T().TableName}]";
        if (!string.IsNullOrWhiteSpace(uslov))
            upit += $" WHERE {uslov}";

        using SqlCommand komanda = KreirajKomandu(upit, parametri);
        using SqlDataReader citac = komanda.ExecuteReader();

        var rezultat = new List<T>();
        while (citac.Read())
        {
            var entitet = new T();
            entitet.Map(citac);
            rezultat.Add(entitet);
        }
        return rezultat;
    }

    public T? VratiPoId<T>(object id) where T : class, IEntity, new()
    {
        string idKolona = new T().IdColumn;
        return VratiPoUslovu<T>($"[{idKolona}] = @id", ("@id", id)).FirstOrDefault();
    }

    // Vraća vrednost primarnog ključa novog reda (IDENTITY ili prirodni ključ)
    public object Dodaj(IEntity entitet)
    {
        Dictionary<string, object?> vrednosti = entitet.GetValues();
        string kolone = string.Join(", ", vrednosti.Keys.Select(k => $"[{k}]"));
        string nazivi = string.Join(", ", vrednosti.Keys.Select(k => "@" + k));

        string upit = $"INSERT INTO [{entitet.TableName}] ({kolone}) " +
                      $"OUTPUT INSERTED.[{entitet.IdColumn}] VALUES ({nazivi})";

        using SqlCommand komanda = KreirajKomandu(upit, UParametre(vrednosti));
        return komanda.ExecuteScalar()
            ?? throw new InvalidOperationException($"Dodavanje u tabelu {entitet.TableName} nije uspelo.");
    }

    public void Izmeni(IEntity entitet)
    {
        Dictionary<string, object?> vrednosti = entitet.GetValues();
        vrednosti.Remove(entitet.IdColumn);

        string postavke = string.Join(", ", vrednosti.Keys.Select(k => $"[{k}] = @{k}"));
        string upit = $"UPDATE [{entitet.TableName}] SET {postavke} WHERE [{entitet.IdColumn}] = @id";

        var parametri = UParametre(vrednosti).Append(("@id", entitet.IdValue)).ToArray();
        using SqlCommand komanda = KreirajKomandu(upit, parametri);

        if (komanda.ExecuteNonQuery() == 0)
            throw new InvalidOperationException($"Zapis u tabeli {entitet.TableName} ne postoji.");
    }

    public void Obrisi(IEntity entitet)
    {
        string upit = $"DELETE FROM [{entitet.TableName}] WHERE [{entitet.IdColumn}] = @id";
        using SqlCommand komanda = KreirajKomandu(upit, [("@id", entitet.IdValue)]);
        komanda.ExecuteNonQuery();
    }

    private static (string Naziv, object? Vrednost)[] UParametre(Dictionary<string, object?> vrednosti)
        => vrednosti.Select(kv => ("@" + kv.Key, kv.Value)).ToArray();

    private SqlCommand KreirajKomandu(string upit, (string Naziv, object? Vrednost)[] parametri)
    {
        var komanda = new SqlCommand(upit, konekcija, transakcija);
        foreach (var (naziv, vrednost) in parametri)
            komanda.Parameters.AddWithValue(naziv, vrednost ?? DBNull.Value);
        return komanda;
    }
}
