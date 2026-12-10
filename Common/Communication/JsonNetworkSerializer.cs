using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Common.Communication;

// Adapter: ostatak aplikacije šalje i prima objekte, a ne bajtove.
// Svaka poruka je jedna linija JSON-a, pa ReadLine() uvek pročita tačno jednu poruku.
public class JsonNetworkSerializer
{
    private static readonly JsonSerializerOptions opcije = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly NetworkStream tok;
    private readonly StreamReader citac;
    private readonly StreamWriter pisac;

    public JsonNetworkSerializer(Socket soket)
    {
        tok = new NetworkStream(soket);
        citac = new StreamReader(tok, Encoding.UTF8);
        pisac = new StreamWriter(tok, new UTF8Encoding(false)) { AutoFlush = true };
    }

    public void Posalji(object poruka)
    {
        pisac.WriteLine(JsonSerializer.Serialize(poruka, opcije));
    }

    public T Primi<T>()
    {
        string? json = citac.ReadLine();
        if (json == null)
            throw new IOException("Druga strana je zatvorila konekciju.");

        return JsonSerializer.Deserialize<T>(json, opcije)
            ?? throw new IOException("Primljena je neispravna poruka.");
    }

    // Argument/Rezultat su tipa object, pa posle deserijalizacije
    // stižu kao JsonElement. Ova metoda ih pretvara u pravi tip.
    public static T? ProcitajTip<T>(object? objekat)
    {
        return objekat switch
        {
            null => default,
            JsonElement element => element.Deserialize<T>(opcije),
            T vrednost => vrednost,
            _ => throw new InvalidCastException($"Nije moguće pretvoriti u {typeof(T).Name}.")
        };
    }

    public void Zatvori()
    {
        citac.Dispose();
        pisac.Dispose();
        tok.Dispose();
    }
}
