namespace Common.Communication;

// Zahtev koji klijent šalje serveru: koja operacija i podaci za nju
public class Request
{
    public Operation Operacija { get; set; }
    public object Argument { get; set; }

    // Prazan konstruktor je potreban da bi JSON mogao da napravi objekat pri prijemu
    public Request()
    {
    }

    public Request(Operation operacija, object argument)
    {
        Operacija = operacija;
        Argument = argument;
    }
}
