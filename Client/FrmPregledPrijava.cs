using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Client;

// Ista forma služi za dve stvari:
// - gost pretražuje prijave po JMBG-u i e-mailu
// - prijavljeni korisnik vidi svoje prijave i može da ih menja i otkazuje
public partial class FrmPregledPrijava : Form
{
    private bool mojePrijave;
    private List<Prijava> prijave = new List<Prijava>();

    public FrmPregledPrijava(bool mojePrijave)
    {
        InitializeComponent();
        this.mojePrijave = mojePrijave;

        dgvPrijave.Columns.Add("StartniBroj", "Startni broj");
        dgvPrijave.Columns.Add("Trka", "Trka");
        dgvPrijave.Columns.Add("Start", "Start");
        dgvPrijave.Columns.Add("Majica", "Majica");
        dgvPrijave.Columns.Add("Paket", "Paket");
        dgvPrijave.Columns.Add("DatumPrijave", "Datum prijave");
        dgvPrijave.Columns.Add("Startnina", "Startnina");
        dgvPrijave.Columns.Add("Status", "Status");

        if (mojePrijave)
        {
            // Korisnik ne pretražuje, pa sakrivamo pretragu i prikazujemo dugmad
            int pomeraj = dgvPrijave.Top - grpPretraga.Top;
            grpPretraga.Visible = false;
            AcceptButton = null;
            dgvPrijave.Top -= pomeraj;
            dgvPrijave.Height += pomeraj;
            btnIzmeni.Visible = true;
            btnOtkazi.Visible = true;
            Text = "Moje prijave";
        }
        else
        {
            dgvPrijave.Height = btnIzmeni.Bottom - dgvPrijave.Top;
        }
    }

    private void FrmPregledPrijava_Load(object sender, EventArgs e)
    {
        if (mojePrijave)
        {
            UcitajMojePrijave();
        }
    }

    private void btnPretrazi_Click(object sender, EventArgs e)
    {
        string jmbg = txtJmbg.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (!JmbgValidator.JeValidan(jmbg) || !EmailValidator.JeValidan(email))
        {
            MessageBox.Show("Unesite ispravan JMBG i e-mail adresu.", "Neispravan unos");
            return;
        }

        try
        {
            PretragaPrijavaDto pretraga = new PretragaPrijavaDto();
            pretraga.JMBG = jmbg;
            pretraga.Email = email;

            PrikaziPrijave(Communication.Instance.VratiPrijave(pretraga));

            if (prijave.Count == 0)
            {
                MessageBox.Show("Nema prijava za unete podatke.");
            }
        }
        catch (Exception ex)
        {
            PrikaziGresku(ex);
        }
    }

    private void UcitajMojePrijave()
    {
        try
        {
            PrikaziPrijave(Communication.Instance.VratiMojePrijave());
        }
        catch (Exception ex)
        {
            PrikaziGresku(ex);
        }
    }

    private void PrikaziPrijave(List<Prijava> lista)
    {
        prijave = lista;
        dgvPrijave.Rows.Clear();

        foreach (Prijava p in prijave)
        {
            string startnina = p.PlacaStartninu ? "Plaća" : "Ne plaća";
            dgvPrijave.Rows.Add(
                p.StartniBroj,
                p.Trka.Naziv,
                p.Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm"),
                p.VelicinaMajice.ToString(),
                Prikaz.NazivPaketa(p.Paket),
                p.DatumPrijave.ToString("dd.MM.yyyy. HH:mm"),
                startnina,
                Prikaz.NazivStatusa(p.Status));
        }
    }

    private void btnIzmeni_Click(object sender, EventArgs e)
    {
        Prijava izabrana = IzabranaPrijava();
        if (izabrana == null)
        {
            return;
        }

        FrmIzmenaPrijave forma = new FrmIzmenaPrijave(izabrana);
        if (forma.ShowDialog() == DialogResult.OK)
        {
            UcitajMojePrijave();
        }
    }

    private void btnOtkazi_Click(object sender, EventArgs e)
    {
        Prijava izabrana = IzabranaPrijava();
        if (izabrana == null)
        {
            return;
        }

        DialogResult odgovor = MessageBox.Show(
            "Da li sigurno želite da otkažete prijavu za trku " + izabrana.Trka.Naziv + "?",
            "Otkazivanje prijave", MessageBoxButtons.YesNo);

        if (odgovor != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Communication.Instance.OtkaziPrijavu(izabrana.PrijavaId);
            MessageBox.Show("Prijava je otkazana.");
            UcitajMojePrijave();
        }
        catch (Exception ex)
        {
            PrikaziGresku(ex);
        }
    }

    // Vraća prijavu iz izabranog reda tabele
    private Prijava IzabranaPrijava()
    {
        if (dgvPrijave.CurrentRow == null)
        {
            MessageBox.Show("Izaberite prijavu iz tabele.");
            return null;
        }

        Prijava prijava = prijave[dgvPrijave.CurrentRow.Index];

        if (prijava.Status != StatusPrijave.UObradi)
        {
            MessageBox.Show("Prijava se može izmeniti ili otkazati najkasnije 48h pre starta.");
            return null;
        }
        return prijava;
    }

    private void PrikaziGresku(Exception ex)
    {
        MessageBox.Show(ex.Message, "Greška");
        if (!Communication.Instance.Povezan)
        {
            Close();
        }
    }
}
