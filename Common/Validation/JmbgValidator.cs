namespace Common.Validation;

// Format JMBG-a: DDMMGGGRRBBBK
// DD - dan, MM - mesec, GGG - poslednje tri cifre godine, RR - region, BBB - broj, K - kontrolna cifra
public static class JmbgValidator
{
    private static readonly int[] tezine = [7, 6, 5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

    public static bool JeValidan(string? jmbg)
    {
        if (!PokusajDatumRodjenja(jmbg, out _))
            return false;

        int suma = 0;
        for (int i = 0; i < 12; i++)
            suma += (jmbg![i] - '0') * tezine[i];

        int kontrolna = 11 - suma % 11;
        if (kontrolna > 9)
            kontrolna = 0;

        return kontrolna == jmbg![12] - '0';
    }

    public static DateTime DatumRodjenja(string jmbg)
    {
        return PokusajDatumRodjenja(jmbg, out DateTime datum)
            ? datum
            : throw new ArgumentException("JMBG nije ispravan.");
    }

    // Broj navršenih godina na zadati dan
    public static int Starost(string jmbg, DateTime naDan)
    {
        DateTime rodjen = DatumRodjenja(jmbg);
        int godine = naDan.Year - rodjen.Year;
        if (rodjen > naDan.Date.AddYears(-godine))
            godine--;
        return godine;
    }

    private static bool PokusajDatumRodjenja(string? jmbg, out DateTime datum)
    {
        datum = default;
        if (jmbg == null || jmbg.Length != 13 || !jmbg.All(char.IsAsciiDigit))
            return false;

        int dan = int.Parse(jmbg[..2]);
        int mesec = int.Parse(jmbg[2..4]);
        int troCifre = int.Parse(jmbg[4..7]);
        int godina = troCifre >= 800 ? 1000 + troCifre : 2000 + troCifre;

        if (mesec < 1 || mesec > 12 || dan < 1 || dan > DateTime.DaysInMonth(godina, mesec))
            return false;

        datum = new DateTime(godina, mesec, dan);
        return true;
    }
}
