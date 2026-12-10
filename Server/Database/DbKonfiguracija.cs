namespace Server.Database;

public static class DbKonfiguracija
{
    // Prilagoditi instanci SQL Servera (npr. "Server=.\\SQLEXPRESS;...")
    public const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=MaratonDB;Integrated Security=True;TrustServerCertificate=True";
}
