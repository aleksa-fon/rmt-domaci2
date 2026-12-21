using Common.Communication;

namespace Client;

public partial class FrmGlavna : Form
{
    public FrmGlavna()
    {
        InitializeComponent();
    }

    private void FrmGlavna_Load(object sender, EventArgs e)
    {
        Povezi();
    }

    private void btnPovezi_Click(object sender, EventArgs e)
    {
        Povezi();
    }

    private void FrmGlavna_FormClosing(object sender, FormClosingEventArgs e)
    {
        Communication.Instance.Raskini();
    }

    private void Povezi()
    {
        try
        {
            Response odgovor = Communication.Instance.Povezi();
            lblPoruka.Text = odgovor.Poruka;

            // Meni pravimo od opcija koje je poslao server
            List<string> opcije = JsonNetworkSerializer.ProcitajTip<List<string>>(odgovor.Rezultat);
            PrikaziOpcije(opcije);
        }
        catch (Exception ex)
        {
            PrikaziPrekid(ex.Message);
        }
    }

    // Za svaku opciju pravi po jedno dugme
    private void PrikaziOpcije(List<string> opcije)
    {
        flpOpcije.Controls.Clear();
        foreach (string opcija in opcije)
        {
            Button dugme = new Button();
            dugme.Text = opcija;
            dugme.Size = new Size(280, 36);
            dugme.Click += Opcija_Click;
            flpOpcije.Controls.Add(dugme);
        }
        btnPovezi.Visible = false;

        if (Communication.Instance.PrijavljeniKorisnik == null)
        {
            lblKorisnik.Text = "Niste prijavljeni na sistem.";
        }
        else
        {
            lblKorisnik.Text = "Prijavljeni ste kao " + Communication.Instance.PrijavljeniKorisnik.Username + ".";
        }
    }

    private void PrikaziPrekid(string poruka)
    {
        lblPoruka.Text = poruka;
        lblKorisnik.Text = "";
        flpOpcije.Controls.Clear();
        btnPovezi.Visible = true;
    }

    private void Opcija_Click(object sender, EventArgs e)
    {
        Button dugme = (Button)sender;

        try
        {
            IzvrsiOpciju(dugme.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška");
        }

        // Ako je veza pukla dok je bila otvorena neka forma
        if (!Communication.Instance.Povezan)
        {
            PrikaziPrekid("Veza sa serverom je prekinuta.");
        }
    }

    private void IzvrsiOpciju(string opcija)
    {
        if (opcija == Opcije.SlobodnaMesta)
        {
            new FrmSlobodnaMesta().ShowDialog();
        }
        else if (opcija == Opcije.PrijavaNaTrku)
        {
            new FrmPrijava().ShowDialog();
        }
        else if (opcija == Opcije.PregledPrijava)
        {
            new FrmPregledPrijava(false).ShowDialog();
        }
        else if (opcija == Opcije.MojePrijave)
        {
            new FrmPregledPrijava(true).ShowDialog();
        }
        else if (opcija == Opcije.Registracija)
        {
            new FrmRegistracija().ShowDialog();
        }
        else if (opcija == Opcije.Login)
        {
            FrmLogin forma = new FrmLogin();
            if (forma.ShowDialog() == DialogResult.OK)
            {
                PrikaziOpcije(Opcije.ZaKorisnika());
            }
        }
        else if (opcija == Opcije.Logout)
        {
            Communication.Instance.Logout();
            PrikaziOpcije(Opcije.ZaGosta());
        }
    }
}
