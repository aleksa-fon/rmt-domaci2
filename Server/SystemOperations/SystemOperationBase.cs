using Common.Domain;
using Microsoft.Data.SqlClient;
using Server.Database;

namespace Server.SystemOperations;

// Osnovna klasa svih sistemskih operacija (Template Method patern).
// Izvrsi() uvek radi isto: otvori konekciju i transakciju, pozove Validiraj()
// i IzvrsiOperaciju(), pa potvrdi (Commit) ili poništi (Rollback) izmene.
// Konkretna operacija piše samo Validiraj() i IzvrsiOperaciju().
public abstract class SystemOperationBase
{
    // Operacije se izvršavaju jedna po jedna, da dva klijenta ne bi
    // istovremeno zauzela poslednje slobodno mesto
    private static object brava = new object();

    protected DbBroker broker;

    public void Izvrsi()
    {
        lock (brava)
        {
            using (SqlConnection konekcija = new SqlConnection(DbKonfiguracija.ConnectionString))
            {
                konekcija.Open();
                SqlTransaction transakcija = konekcija.BeginTransaction();
                broker = new DbBroker(konekcija, transakcija);

                try
                {
                    Validiraj();
                    IzvrsiOperaciju();
                    transakcija.Commit();
                }
                catch
                {
                    transakcija.Rollback();
                    throw;
                }
            }
        }
    }

    // Provere pre izvršenja. Operacija koja nema provere ne mora da je piše.
    protected virtual void Validiraj()
    {
    }

    protected abstract void IzvrsiOperaciju();

    // Proverava da li JMBG postoji u bazi građana i da li se ime i prezime poklapaju
    protected Gradjanin ProveriIdentitet(string jmbg, string ime, string prezime)
    {
        if (string.IsNullOrWhiteSpace(ime) || string.IsNullOrWhiteSpace(prezime))
        {
            throw new PoslovniIzuzetak("Ime i prezime su obavezni.");
        }

        if (!Common.Validation.JmbgValidator.JeValidan(jmbg))
        {
            throw new PoslovniIzuzetak("JMBG nije ispravan.");
        }

        Gradjanin gradjanin = broker.VratiGradjanina(jmbg);
        if (gradjanin == null)
        {
            throw new PoslovniIzuzetak("Građanin sa unetim JMBG-om ne postoji u bazi građana.");
        }

        bool istoIme = gradjanin.Ime.Trim().ToLower() == ime.Trim().ToLower();
        bool istoPrezime = gradjanin.Prezime.Trim().ToLower() == prezime.Trim().ToLower();
        if (!istoIme || !istoPrezime)
        {
            throw new PoslovniIzuzetak("Ime i prezime se ne poklapaju sa unetim JMBG-om.");
        }

        return gradjanin;
    }
}
