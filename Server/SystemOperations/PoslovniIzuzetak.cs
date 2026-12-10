namespace Server.SystemOperations;

// Prekršeno poslovno pravilo. Poruka se šalje klijentu onakva kakva jeste.
public class PoslovniIzuzetak(string poruka) : Exception(poruka);
