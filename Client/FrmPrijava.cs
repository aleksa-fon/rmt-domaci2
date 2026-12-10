using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Client;

public partial class FrmPrijava : Form
{
    private readonly Korisnik? korisnik = ClientController.Instanca.PrijavljeniKorisnik;

    public FrmPrijava()
    {
        InitializeComponent();

        if (korisnik != null)
            PrilagodiZaKorisnika();
        else
            SakrijIzborPaketa();
    }

    // VIP paket mogu da izaberu samo registrovani korisnici
    private void SakrijIzborPaketa()
    {
        int visinaReda = cmbPaket.Top - cmbMajica.Top;
        lblPaket.Visible = false;
        cmbPaket.Visible = false;
        grpTrka.Height -= visinaReda;
        btnPrijavi.Top -= visinaReda;
        btnOdustani.Top -= visinaReda;
        ClientSize = new Size(ClientSize.Width, ClientSize.Height - visinaReda);
    }

    // Prijavljeni korisnik unosi samo trku i veličinu majice
    private void PrilagodiZaKorisnika()
    {
        int pomeraj = grpTrka.Top - grpLicniPodaci.Top;
        grpLicniPodaci.Visible = false;
        grpTrka.Top -= pomeraj;
        btnPrijavi.Top -= pomeraj;
        btnOdustani.Top -= pomeraj;
        ClientSize = new Size(ClientSize.Width, ClientSize.Height - pomeraj);
        Text = $"Prijava na trku - {korisnik!.Username}";
    }

    private void FrmPrijava_Load(object sender, EventArgs e)
    {
        try
        {
            List<SlobodnaMestaDto> otvorene = ClientController.Instanca.VratiSlobodnaMesta()
                .Where(m => m.PrijaveOtvorene)
                .ToList();

            if (otvorene.Count == 0)
            {
                MessageBox.Show("Prijave za sve trke su zatvorene.", "Obaveštenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            cmbTrka.DataSource = otvorene;
            cmbMajica.DataSource = Enum.GetValues<VelicinaMajice>();

            cmbPaket.DisplayMember = "Naziv";
            cmbPaket.ValueMember = "Vrednost";
            cmbPaket.DataSource = Enum.GetValues<Paket>()
                .Select(p => new { Vrednost = p, Naziv = Prikaz.NazivPaketa(p) })
                .ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void btnPrijavi_Click(object sender, EventArgs e)
    {
        string? greska = ValidirajUnos();
        if (greska != null)
        {
            MessageBox.Show(greska, "Neispravan unos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Za prijavljenog korisnika server sam popunjava lične podatke
        var prijava = new Prijava
        {
            Gradjanin = korisnik != null ? korisnik.Gradjanin : new Gradjanin
            {
                Ime = txtIme.Text.Trim(),
                Prezime = txtPrezime.Text.Trim(),
                JMBG = txtJmbg.Text.Trim()
            },
            Email = korisnik != null ? korisnik.Email : txtEmail.Text.Trim(),
            Trka = ((SlobodnaMestaDto)cmbTrka.SelectedItem!).Trka,
            VelicinaMajice = (VelicinaMajice)cmbMajica.SelectedItem!,
            Paket = korisnik != null ? (Paket)cmbPaket.SelectedValue! : Paket.Obican
        };

        try
        {
            Prijava kreirana = ClientController.Instanca.KreirajPrijavu(prijava);
            string putanja = PotvrdaPrijave.Sacuvaj(kreirana);

            MessageBox.Show(
                $"Prijava je uspešno kreirana.\nStartni broj: {kreirana.StartniBroj}\n" +
                $"Startni paket: {Prikaz.NazivPaketa(kreirana.Paket)}\n\n" +
                $"Potvrda o prijavi je sačuvana u fajlu:\n{putanja}",
                "Uspešna prijava", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Prijava nije uspela", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }

    // Brza provera na klijentu; server svejedno proverava sve
    private string? ValidirajUnos()
    {
        var greske = new List<string>();

        if (korisnik == null)
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text)) greske.Add("Ime je obavezno.");
            if (string.IsNullOrWhiteSpace(txtPrezime.Text)) greske.Add("Prezime je obavezno.");
            if (!JmbgValidator.JeValidan(txtJmbg.Text.Trim())) greske.Add("JMBG nije ispravan.");
            if (!EmailValidator.JeValidan(txtEmail.Text.Trim())) greske.Add("E-mail adresa nije ispravna.");
        }
        if (cmbTrka.SelectedItem == null) greske.Add("Izaberite trku.");
        if (cmbMajica.SelectedItem == null) greske.Add("Izaberite veličinu majice.");

        return greske.Count == 0 ? null : string.Join(Environment.NewLine, greske);
    }
}
