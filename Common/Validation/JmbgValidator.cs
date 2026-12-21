namespace Common.Validation;

// JMBG ima 13 cifara: DDMMGGGRRBBBK
// DD - dan, MM - mesec, GGG - poslednje tri cifre godine rođenja, RR - region,
// BBB - redni broj, K - kontrolna cifra
public static class JmbgValidator
{
    public static bool JeValidan(string jmbg)
    {
        if (jmbg == null || jmbg.Length != 13)
        {
            return false;
        }

        foreach (char znak in jmbg)
        {
            if (znak < '0' || znak > '9')
            {
                return false;
            }
        }

        // Datum rođenja mora da postoji (npr. 31.02. ne postoji)
        try
        {
            DatumRodjenja(jmbg);
        }
        catch
        {
            return false;
        }

        // Kontrolna cifra
        int[] tezine = { 7, 6, 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int suma = 0;
        for (int i = 0; i < 12; i++)
        {
            int cifra = jmbg[i] - '0';
            suma += cifra * tezine[i];
        }

        int kontrolna = 11 - suma % 11;
        if (kontrolna > 9)
        {
            kontrolna = 0;
        }

        int poslednjaCifra = jmbg[12] - '0';
        return kontrolna == poslednjaCifra;
    }

    public static DateTime DatumRodjenja(string jmbg)
    {
        int dan = int.Parse(jmbg.Substring(0, 2));
        int mesec = int.Parse(jmbg.Substring(2, 2));
        int godina = int.Parse(jmbg.Substring(4, 3));

        // 990 -> 1990, 009 -> 2009
        if (godina >= 800)
        {
            godina = 1000 + godina;
        }
        else
        {
            godina = 2000 + godina;
        }

        // Ako datum ne postoji, DateTime baca izuzetak
        return new DateTime(godina, mesec, dan);
    }

    // Koliko godina osoba ima na zadati dan
    public static int Starost(string jmbg, DateTime naDan)
    {
        DateTime rodjen = DatumRodjenja(jmbg);
        int godine = naDan.Year - rodjen.Year;

        // Ako te godine još nije imala rođendan, oduzimamo jednu godinu
        if (rodjen > naDan.Date.AddYears(-godine))
        {
            godine--;
        }
        return godine;
    }
}
