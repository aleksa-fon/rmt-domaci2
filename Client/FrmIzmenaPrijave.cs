using Common.Domain;

namespace Client;

public partial class FrmIzmenaPrijave : Form
{
    private readonly Prijava prijava;

    public FrmIzmenaPrijave(Prijava prijava)
    {
        InitializeComponent();
        this.prijava = prijava;
        Text = $"Izmena prijave - startni broj {prijava.StartniBroj}";
    }

    private void FrmIzmenaPrijave_Load(object sender, EventArgs e)
    {
        try
        {
            List<Trka> trke = ClientController.Instanca.VratiSlobodnaMesta()
                .Where(m => m.PrijaveOtvorene)
                .Select(m => m.Trka)
                .ToList();

            cmbTrka.DataSource = trke;
            cmbTrka.SelectedItem = trke.FirstOrDefault(t => t.TrkaId == prijava.Trka.TrkaId);

            cmbMajica.DataSource = Enum.GetValues<VelicinaMajice>();
            cmbMajica.SelectedItem = prijava.VelicinaMajice;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void btnSacuvaj_Click(object sender, EventArgs e)
    {
        if (cmbTrka.SelectedItem is not Trka trka || cmbMajica.SelectedItem is not VelicinaMajice majica)
        {
            MessageBox.Show("Izaberite trku i veličinu majice.", "Neispravan unos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var izmena = new Prijava
        {
            PrijavaId = prijava.PrijavaId,
            Trka = trka,
            VelicinaMajice = majica
        };

        try
        {
            Prijava izmenjena = ClientController.Instanca.IzmeniPrijavu(izmena);
            string putanja = PotvrdaPrijave.Sacuvaj(izmenjena);

            MessageBox.Show(
                $"Prijava je uspešno izmenjena.\nStartni broj: {izmenjena.StartniBroj}\n\n" +
                $"Nova potvrda o prijavi je sačuvana u fajlu:\n{putanja}",
                "Uspešna izmena", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Izmena nije uspela", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }
}
