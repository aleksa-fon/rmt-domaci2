using Common.Domain;
using Common.Dto;

namespace Client;

public partial class FrmIzmenaPrijave : Form
{
    private Prijava prijava;

    public FrmIzmenaPrijave(Prijava prijava)
    {
        InitializeComponent();
        this.prijava = prijava;
        Text = "Izmena prijave - startni broj " + prijava.StartniBroj;
    }

    private void FrmIzmenaPrijave_Load(object sender, EventArgs e)
    {
        try
        {
            // Nudimo samo trke za koje su prijave još otvorene
            List<Trka> trke = new List<Trka>();
            foreach (SlobodnaMestaDto m in Communication.Instance.VratiSlobodnaMesta())
            {
                if (m.PrijaveOtvorene)
                {
                    trke.Add(m.Trka);
                }
            }
            cmbTrka.DataSource = trke;
            cmbMajica.DataSource = Enum.GetValues(typeof(VelicinaMajice));

            // Unapred izaberemo trenutnu trku i majicu
            for (int i = 0; i < trke.Count; i++)
            {
                if (trke[i].TrkaId == prijava.Trka.TrkaId)
                {
                    cmbTrka.SelectedIndex = i;
                }
            }
            cmbMajica.SelectedItem = prijava.VelicinaMajice;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška");
            Close();
        }
    }

    private void btnSacuvaj_Click(object sender, EventArgs e)
    {
        if (cmbTrka.SelectedItem == null)
        {
            MessageBox.Show("Izaberite trku.");
            return;
        }

        Prijava izmena = new Prijava();
        izmena.PrijavaId = prijava.PrijavaId;
        izmena.Trka = (Trka)cmbTrka.SelectedItem;
        izmena.VelicinaMajice = (VelicinaMajice)cmbMajica.SelectedItem;

        try
        {
            Prijava izmenjena = Communication.Instance.IzmeniPrijavu(izmena);
            string putanja = PotvrdaPrijave.Sacuvaj(izmenjena);

            MessageBox.Show("Prijava je uspešno izmenjena.\n" +
                            "Startni broj: " + izmenjena.StartniBroj + "\n\n" +
                            "Nova potvrda je sačuvana u fajlu:\n" + putanja, "Uspešna izmena");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Izmena nije uspela");
            if (!Communication.Instance.Povezan)
            {
                Close();
            }
        }
    }
}
