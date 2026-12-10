using Common.Communication;

namespace Server;

public partial class FrmServer : Form
{
    private readonly MrezniServer server = new();

    public FrmServer()
    {
        InitializeComponent();
        server.NovaPoruka += DodajULog;
        OsveziDugmad();
    }

    private void btnPokreni_Click(object sender, EventArgs e)
    {
        try
        {
            server.Pokreni(Konfiguracija.Port);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Server nije moguće pokrenuti: {ex.Message}", "Greška",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        OsveziDugmad();
    }

    private void btnZaustavi_Click(object sender, EventArgs e)
    {
        server.Zaustavi();
        OsveziDugmad();
    }

    private void FrmServer_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (server.Pokrenut)
            server.Zaustavi();
    }

    // Događaj stiže iz mrežne niti, a kontrole sme da menja samo UI nit
    private void DodajULog(string poruka)
    {
        if (IsDisposed)
            return;

        if (InvokeRequired)
        {
            BeginInvoke(() => DodajULog(poruka));
            return;
        }

        lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {poruka}");
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void OsveziDugmad()
    {
        btnPokreni.Enabled = !server.Pokrenut;
        btnZaustavi.Enabled = server.Pokrenut;
        lblStatus.Text = server.Pokrenut
            ? $"Server radi na portu {Konfiguracija.Port}"
            : "Server nije pokrenut";
    }
}
