using Common.Communication;

namespace Server;

public partial class FrmServer : Form
{
    private MrezniServer server = new MrezniServer();

    public FrmServer(bool automatskiStart)
    {
        InitializeComponent();
        server.NovaPoruka += DodajULog;
        OsveziDugmad();

        if (automatskiStart)
        {
            PokreniServer();
        }
    }

    private void btnPokreni_Click(object sender, EventArgs e)
    {
        PokreniServer();
    }

    private void btnZaustavi_Click(object sender, EventArgs e)
    {
        server.Zaustavi();
        OsveziDugmad();
    }

    private void FrmServer_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (server.Pokrenut)
        {
            server.Zaustavi();
        }
    }

    private void PokreniServer()
    {
        try
        {
            server.Pokreni(Konfiguracija.Port);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Server nije moguće pokrenuti: " + ex.Message);
        }
        OsveziDugmad();
    }

    // Poruke stižu iz drugih niti, a kontrole na formi sme da menja samo glavna (UI) nit.
    // Zato se poziv preko Invoke prebacuje na glavnu nit.
    private void DodajULog(string poruka)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => DodajULog(poruka)));
            return;
        }

        lstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + poruka);
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void OsveziDugmad()
    {
        btnPokreni.Enabled = !server.Pokrenut;
        btnZaustavi.Enabled = server.Pokrenut;

        if (server.Pokrenut)
        {
            lblStatus.Text = "Server radi na portu " + Konfiguracija.Port;
        }
        else
        {
            lblStatus.Text = "Server nije pokrenut";
        }
    }
}
