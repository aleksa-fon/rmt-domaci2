using System.Security.Cryptography;

namespace Server.Rules;

// Šifre se ne čuvaju u bazi, već samo PBKDF2 hash sa slučajnom solju.
// Format: iteracije.so.hash (so i hash su u Base64)
public static class LozinkaHasher
{
    private const int Iteracije = 100_000;
    private const int DuzinaSoli = 16;
    private const int DuzinaHasha = 32;

    public static string Hesiraj(string lozinka)
    {
        byte[] so = RandomNumberGenerator.GetBytes(DuzinaSoli);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(lozinka, so, Iteracije, HashAlgorithmName.SHA256, DuzinaHasha);
        return $"{Iteracije}.{Convert.ToBase64String(so)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Proveri(string lozinka, string sacuvaniHash)
    {
        string[] delovi = sacuvaniHash.Split('.');
        if (delovi.Length != 3 || !int.TryParse(delovi[0], out int iteracije))
            return false;

        byte[] so = Convert.FromBase64String(delovi[1]);
        byte[] ocekivani = Convert.FromBase64String(delovi[2]);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(lozinka, so, iteracije, HashAlgorithmName.SHA256, ocekivani.Length);

        return CryptographicOperations.FixedTimeEquals(hash, ocekivani);
    }
}
