namespace Client;

// Veza sa serverom ne postoji ili je prekinuta
public class KomunikacijaIzuzetak(string poruka) : Exception(poruka);

// Server je obradio zahtev, ali ga je odbio (npr. nema slobodnih mesta)
public class ServerIzuzetak(string poruka) : Exception(poruka);
