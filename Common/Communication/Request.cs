namespace Common.Communication;

public class Request
{
    public Operation Operacija { get; set; }
    public object? Argument { get; set; }

    // Potreban za deserijalizaciju
    public Request() { }

    public Request(Operation operacija, object? argument = null)
    {
        Operacija = operacija;
        Argument = argument;
    }
}
