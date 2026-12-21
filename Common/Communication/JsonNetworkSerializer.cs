using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Common.Communication;

// Šalje i prima objekte preko soketa.
// Svaki objekat se pretvori u JSON i pošalje kao jedna linija teksta,
// pa druga strana sa ReadLine() uvek pročita tačno jednu poruku.
public class JsonNetworkSerializer
{
    private NetworkStream tok;
    private StreamReader citac;
    private StreamWriter pisac;

    public JsonNetworkSerializer(Socket soket)
    {
        tok = new NetworkStream(soket);
        citac = new StreamReader(tok, Encoding.UTF8);
        pisac = new StreamWriter(tok, new UTF8Encoding(false));
        pisac.AutoFlush = true;
    }

    public void Posalji(object poruka)
    {
        string json = JsonSerializer.Serialize(poruka);
        pisac.WriteLine(json);
    }

    public T Primi<T>()
    {
        string json = citac.ReadLine();
        if (json == null)
        {
            throw new IOException("Druga strana je zatvorila konekciju.");
        }
        return JsonSerializer.Deserialize<T>(json);
    }

    // Argument i Rezultat su tipa object, pa posle prijema stižu kao JsonElement.
    // Ova metoda ih pretvara u tip koji nam treba, npr. ProcitajTip<Prijava>(zahtev.Argument).
    public static T ProcitajTip<T>(object objekat)
    {
        if (objekat == null)
        {
            return default(T);
        }
        JsonElement element = (JsonElement)objekat;
        return element.Deserialize<T>();
    }

    public void Zatvori()
    {
        citac.Close();
        pisac.Close();
        tok.Close();
    }
}
