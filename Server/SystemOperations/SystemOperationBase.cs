using Microsoft.Data.SqlClient;
using Server.Database;
using Server.Repository;

namespace Server.SystemOperations;

// Template Method: redosled koraka je fiksan (konekcija -> transakcija -> validacija ->
// izvršenje -> commit/rollback), a konkretne operacije menjaju samo Validiraj i IzvrsiOperaciju.
public abstract class SystemOperationBase
{
    // Sistemske operacije se izvršavaju jedna po jedna. Tako dva klijenta ne mogu
    // istovremeno da zauzmu poslednje slobodno mesto ili isti startni broj.
    private static readonly object brava = new();

    protected GenericRepository Repozitorijum { get; private set; } = null!;

    public void Izvrsi()
    {
        lock (brava)
        {
            using var konekcija = new SqlConnection(DbKonfiguracija.ConnectionString);
            konekcija.Open();
            using SqlTransaction transakcija = konekcija.BeginTransaction();
            Repozitorijum = new GenericRepository(konekcija, transakcija);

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

    protected virtual void Validiraj() { }

    protected abstract void IzvrsiOperaciju();
}
