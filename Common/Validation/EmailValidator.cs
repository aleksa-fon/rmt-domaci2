namespace Common.Validation;

public static class EmailValidator
{
    // Proverava da li e-mail izgleda kao ime@domen.nesto
    public static bool JeValidan(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 100 || email.Contains(" "))
        {
            return false;
        }

        int majmun = email.IndexOf('@');
        if (majmun <= 0 || majmun != email.LastIndexOf('@'))
        {
            return false;
        }

        // Posle @ mora da postoji tačka, i ne sme biti na samom kraju
        int tacka = email.LastIndexOf('.');
        return tacka > majmun + 1 && tacka < email.Length - 2;
    }
}
