using System.Text;
using Common.Domain;

namespace Client;

// Pravi tekstualni fajl sa podacima prijave
public static class PotvrdaPrijave
{
    // Vraća putanju sačuvanog fajla
    public static string Sacuvaj(Prijava prijava)
    {
        string dokumenti = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string folder = Path.Combine(dokumenti, "Beogradski maraton 2027");
        Directory.CreateDirectory(folder);

        string nazivFajla = "Prijava_" + prijava.Trka.Naziv.Replace(' ', '_') + "_" + prijava.StartniBroj + ".txt";
        string putanja = Path.Combine(folder, nazivFajla);

        File.WriteAllText(putanja, Tekst(prijava), Encoding.UTF8);
        return putanja;
    }

    private static string Tekst(Prijava prijava)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("BEOGRADSKI MARATON 2027 - POTVRDA O PRIJAVI");
        sb.AppendLine("==================================================");
        sb.AppendLine("Startni broj:     " + prijava.StartniBroj);
        sb.AppendLine("Ime:              " + prijava.Gradjanin.Ime);
        sb.AppendLine("Prezime:          " + prijava.Gradjanin.Prezime);
        sb.AppendLine("JMBG:             " + prijava.Gradjanin.JMBG);
        sb.AppendLine("E-mail:           " + prijava.Email);
        sb.AppendLine("Trka:             " + prijava.Trka.Naziv + " (" + prijava.Trka.DuzinaKm.ToString("0.###") + " km)");
        sb.AppendLine("Datum i vreme:    " + prijava.Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm"));
        sb.AppendLine("Veličina majice:  " + prijava.VelicinaMajice);
        sb.AppendLine("Startni paket:    " + Prikaz.NazivPaketa(prijava.Paket));
        sb.AppendLine("Datum prijave:    " + prijava.DatumPrijave.ToString("dd.MM.yyyy. HH:mm"));
        sb.AppendLine("--------------------------------------------------");

        if (prijava.PlacaStartninu)
        {
            sb.AppendLine("Startnina: PLAĆA SE (na dan trke imate između 18 i 70 godina).");
        }
        else
        {
            sb.AppendLine("Startnina: NE PLAĆA SE (na dan trke imate manje od 18 ili više od 70 godina).");
        }
        return sb.ToString();
    }
}
