using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Client;

public partial class FrmPrijava : Form
{
    private Korisnik korisnik;

    public FrmPrijava()
    {
        InitializeComponent();

        korisnik = Communication.Instance.PrijavljeniKorisnik;

        if (korisnik != null)
        {
            // Prijavljeni korisnik ne unosi lične podatke, pa tu grupu sakrivamo
            int pomeraj = grpTrka.Top - grpLicniPodaci.Top;
            grpLicniPodaci.Visible = false;
            grpTrka.Top -= pomeraj;
            btnPrijavi.Top -= pomeraj;
            btnOdustani.Top -= pomeraj;
            Height -= pomeraj;
            Text = "Prijava na trku - " + korisnik.Username;
        }
        else
        {
            // Gost ne može da bira VIP paket, pa sakrivamo izbor paketa
            int visinaReda = cmbPaket.Top - cmbMajica.Top;
            lblPaket.Visible = false;
            cmbPaket.Visible = false;
            grpTrka.Height -= visinaReda;
            btnPrijavi.Top -= visinaReda;
            btnOdustani.Top -= visinaReda;
            Height -= visinaReda;
        }
    }

    private void FrmPrijava_Load(object sender, EventArgs e)
    {
        try
        {
            // U listi trka su samo one za koje su prijave još otvorene
            List<SlobodnaMestaDto> otvorene = new List<SlobodnaMestaDto>();
            foreach (SlobodnaMestaDto m in Communication.Instance.VratiSlobodnaMesta())
            {
                if (m.PrijaveOtvorene)
                {
                    otvorene.Add(m);
                }
            }

            if (otvorene.Count == 0)
            {
                MessageBox.Show("Prijave za sve trke su zatvorene.");
                Close();
                return;
            }

            cmbTrka.DataSource = otvorene;
            cmbMajica.DataSource = Enum.GetValues(typeof(VelicinaMajice));
            cmbPaket.Items.Add("Običan");
            cmbPaket.Items.Add("VIP");
            cmbPaket.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška");
            Close();
        }
    }

    private void btnPrijavi_Click(object sender, EventArgs e)
    {
        if (!ProveriUnos())
        {
            return;
        }

        SlobodnaMestaDto izabrana = (SlobodnaMestaDto)cmbTrka.SelectedItem;

        Prijava prijava = new Prijava();
        prijava.Trka = izabrana.Trka;
        prijava.VelicinaMajice = (VelicinaMajice)cmbMajica.SelectedItem;
        prijava.Paket = (Paket)cmbPaket.SelectedIndex;   // 0 = Obican, 1 = VIP

        // Za prijavljenog korisnika server sam popunjava lične podatke
        if (korisnik == null)
        {
            prijava.Gradjanin = new Gradjanin();
            prijava.Gradjanin.Ime = txtIme.Text.Trim();
            prijava.Gradjanin.Prezime = txtPrezime.Text.Trim();
            prijava.Gradjanin.JMBG = txtJmbg.Text.Trim();
            prijava.Email = txtEmail.Text.Trim();
        }

        try
        {
            Prijava kreirana = Communication.Instance.KreirajPrijavu(prijava);
            string putanja = PotvrdaPrijave.Sacuvaj(kreirana);

            MessageBox.Show("Prijava je uspešno kreirana.\n" +
                            "Startni broj: " + kreirana.StartniBroj + "\n\n" +
                            "Potvrda je sačuvana u fajlu:\n" + putanja, "Uspešna prijava");
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Prijava nije uspela");
            if (!Communication.Instance.Povezan)
            {
                Close();
            }
        }
    }

    // Provera na klijentu, da korisnik odmah vidi grešku. Server svejedno proverava sve.
    private bool ProveriUnos()
    {
        string greske = "";

        if (korisnik == null)
        {
            if (txtIme.Text.Trim() == "")
            {
                greske += "Ime je obavezno.\n";
            }
            if (txtPrezime.Text.Trim() == "")
            {
                greske += "Prezime je obavezno.\n";
            }
            if (!JmbgValidator.JeValidan(txtJmbg.Text.Trim()))
            {
                greske += "JMBG nije ispravan.\n";
            }
            if (!EmailValidator.JeValidan(txtEmail.Text.Trim()))
            {
                greske += "E-mail adresa nije ispravna.\n";
            }
        }

        if (cmbTrka.SelectedItem == null)
        {
            greske += "Izaberite trku.\n";
        }

        if (greske != "")
        {
            MessageBox.Show(greske, "Neispravan unos");
            return false;
        }
        return true;
    }
}
