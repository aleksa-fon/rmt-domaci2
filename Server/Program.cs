namespace Server;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Pokreni.bat pokreće server sa argumentom --start, pa server odmah počinje da radi
        bool automatskiStart = args.Length > 0 && args[0] == "--start";
        Application.Run(new FrmServer(automatskiStart));
    }
}
