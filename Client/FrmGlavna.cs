using Common.Communication;

namespace Client;

public partial class FrmGlavna : Form
{
    public FrmGlavna()
    {
        InitializeComponent();
    }

    private void FrmGlavna_Load(object sender, EventArgs e) => Povezi();

    private void btnPovezi_Click(object sender, EventArgs e) => Povezi();

    private void FrmGlavna_FormClosing(object sender, FormClosingEventArgs e)
    {
        ClientController.Instanca.Raskini();
    }

    private void Povezi()
    {
        try
        {
            var (poruka, opcije) = ClientController.Instanca.Povezi();
            lblPoruka.Text = poruka;
            PrikaziOpcije(opcije);
        }
        catch (Exception ex)
        {
            PrikaziPrekid(ex.Message);
        }
    }

    // Meni se pravi od opcija koje je poslao server
    private void PrikaziOpcije(List<string> opcije)
    {
        flpOpcije.Controls.Clear();
        foreach (string opcija in opcije)
        {
            var dugme = new Button
            {
                Text = opcija,
                Tag = opcija,
                Size = new Size(280, 36),
                UseVisualStyleBackColor = true
            };
            dugme.Click += Opcija_Click;
            flpOpcije.Controls.Add(dugme);
        }
        btnPovezi.Visible = false;

        var korisnik = ClientController.Instanca.PrijavljeniKorisnik;
        lblKorisnik.Text = korisnik == null
            ? "Niste prijavljeni na sistem."
            : $"Prijavljeni ste kao {korisnik.Username} ({korisnik.Gradjanin}).";
    }

    private void PrikaziPrekid(string poruka)
    {
        lblPoruka.Text = poruka;
        lblKorisnik.Text = "";
        flpOpcije.Controls.Clear();
        btnPovezi.Visible = true;
    }

    private void Opcija_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: string opcija })
            return;

        try
        {
            IzvrsiOpciju(opcija);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Veza je mogla da pukne dok je bila otvorena neka druga forma
        if (!ClientController.Instanca.Povezan)
            PrikaziPrekid("Veza sa serverom je prekinuta.");
    }

    private void IzvrsiOpciju(string opcija)
    {
        switch (opcija)
        {
            case Opcije.SlobodnaMesta:
                using (var forma = new FrmSlobodnaMesta())
                    forma.ShowDialog(this);
                break;

            case Opcije.PrijavaNaTrku:
                using (var forma = new FrmPrijava())
                    forma.ShowDialog(this);
                break;

            case Opcije.PregledPrijava:
                using (var forma = new FrmPregledPrijava())
                    forma.ShowDialog(this);
                break;

            case Opcije.MojePrijave:
                using (var forma = new FrmPregledPrijava(mojePrijave: true))
                    forma.ShowDialog(this);
                break;

            case Opcije.Registracija:
                using (var forma = new FrmRegistracija())
                    forma.ShowDialog(this);
                break;

            case Opcije.Login:
                using (var forma = new FrmLogin())
                {
                    if (forma.ShowDialog(this) == DialogResult.OK)
                        PrikaziOpcije(forma.Opcije);
                }
                break;

            case Opcije.Logout:
                PrikaziOpcije(ClientController.Instanca.Logout());
                break;

            default:
                MessageBox.Show($"Opcija \"{opcija}\" još nije dostupna.", "Obaveštenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                break;
        }
    }
}
