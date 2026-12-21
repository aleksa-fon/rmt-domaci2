namespace Server.SystemOperations;

// Izuzetak za prekršeno poslovno pravilo (npr. "Nema slobodnih mesta").
// Njegova poruka se šalje klijentu, za razliku od ostalih grešaka.
public class PoslovniIzuzetak : Exception
{
    public PoslovniIzuzetak(string poruka) : base(poruka)
    {
    }
}
