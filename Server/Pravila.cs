using System.Security.Cryptography;
using System.Text;
using Common.Domain;
using Common.Validation;

namespace Server;

// Poslovna pravila maratona na jednom mestu
public static class Pravila
{
    // Prijave, izmene i otkazivanja se zatvaraju 48h pre starta
    public static bool PrijaveOtvorene(Trka trka)
    {
        return DateTime.Now < trka.DatumVremeStarta.AddHours(-48);
    }

    public static StatusPrijave OdrediStatus(Trka trka)
    {
        if (DateTime.Now >= trka.DatumVremeStarta)
        {
            return StatusPrijave.Zavrsena;
        }
        if (PrijaveOtvorene(trka))
        {
            return StatusPrijave.UObradi;
        }
        return StatusPrijave.Zakljucana;
    }

    // Startninu plaćaju lica od 18 do 70 godina (godine na dan trke)
    public static bool PlacaStartninu(string jmbg, Trka trka)
    {
        int godine = JmbgValidator.Starost(jmbg, trka.DatumVremeStarta);
        return godine >= 18 && godine <= 70;
    }

    // U bazi se ne čuva šifra, nego njen SHA-256 hash
    public static string HesirajLozinku(string lozinka)
    {
        byte[] bajtovi = Encoding.UTF8.GetBytes(lozinka);
        byte[] hash = SHA256.HashData(bajtovi);
        return Convert.ToHexString(hash);
    }
}
