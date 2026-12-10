using Common.Domain;
using Common.Dto;
using Common.Validation;

namespace Client;

public partial class FrmPregledPrijava : Form
{
    private readonly bool mojePrijave;
    private List<Prijava> prijave = [];

    // mojePrijave = true: prijavljeni korisnik vidi svoje prijave bez pretrage
    public FrmPregledPrijava(bool mojePrijave = false)
    {
        InitializeComponent();
        this.mojePrijave = mojePrijave;

        if (mojePrijave)
            PrilagodiZaKorisnika();
        else
            dgvPrijave.Height = btnIzmeni.Bottom - dgvPrijave.Top;
    }

    private void PrilagodiZaKorisnika()
    {
        int pomeraj = dgvPrijave.Top - grpPretraga.Top;
        grpPretraga.Visible = false;
        AcceptButton = null;
        dgvPrijave.Top -= pomeraj;
        dgvPrijave.Height += pomeraj;
        btnIzmeni.Visible = true;
        btnOtkazi.Visible = true;
        Text = "Moje prijave";
    }

    private void FrmPregledPrijava_Load(object sender, EventArgs e)
    {
        if (mojePrijave)
            UcitajMojePrijave();
        else
            ActiveControl = txtJmbg;
    }

    private void UcitajMojePrijave()
    {
        try
        {
            PrikaziPrijave(ClientController.Instanca.VratiMojePrijave());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }

    private void btnPretrazi_Click(object sender, EventArgs e)
    {
        string jmbg = txtJmbg.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (!JmbgValidator.JeValidan(jmbg) || !EmailValidator.JeValidan(email))
        {
            MessageBox.Show("Unesite ispravan JMBG i e-mail adresu.", "Neispravan unos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            List<Prijava> prijave = ClientController.Instanca.VratiPrijave(
                new PretragaPrijavaDto { JMBG = jmbg, Email = email });

            PrikaziPrijave(prijave);

            if (prijave.Count == 0)
                MessageBox.Show("Nema prijava za unete podatke.", "Obaveštenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }

    private void PrikaziPrijave(List<Prijava> prijave)
    {
        this.prijave = prijave;
        dgvPrijave.DataSource = prijave
            .Select(p => new
            {
                StartniBroj = p.StartniBroj,
                Trka = p.Trka.Naziv,
                Start = p.Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm"),
                Majica = p.VelicinaMajice.ToString(),
                Paket = Prikaz.NazivPaketa(p.Paket),
                DatumPrijave = p.DatumPrijave.ToString("dd.MM.yyyy. HH:mm"),
                Startnina = p.PlacaStartninu ? "Plaća" : "Ne plaća",
                Status = Prikaz.NazivStatusa(p.Status)
            })
            .ToList();

        dgvPrijave.Columns["StartniBroj"]!.HeaderText = "Startni broj";
        dgvPrijave.Columns["DatumPrijave"]!.HeaderText = "Datum prijave";
    }

    private void btnIzmeni_Click(object sender, EventArgs e)
    {
        Prijava? izabrana = IzabranaPrijava();
        if (izabrana == null || !MozeDaSeMenja(izabrana))
            return;

        using var forma = new FrmIzmenaPrijave(izabrana);
        if (forma.ShowDialog(this) == DialogResult.OK)
            UcitajMojePrijave();
    }

    private void btnOtkazi_Click(object sender, EventArgs e)
    {
        Prijava? izabrana = IzabranaPrijava();
        if (izabrana == null || !MozeDaSeMenja(izabrana))
            return;

        var potvrda = MessageBox.Show(
            $"Da li sigurno želite da otkažete prijavu za trku \"{izabrana.Trka.Naziv}\" " +
            $"(startni broj {izabrana.StartniBroj})?",
            "Otkazivanje prijave", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (potvrda != DialogResult.Yes)
            return;

        try
        {
            ClientController.Instanca.OtkaziPrijavu(izabrana.PrijavaId);
            MessageBox.Show("Prijava je otkazana.", "Otkazivanje prijave",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            UcitajMojePrijave();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Otkazivanje nije uspelo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }

    private Prijava? IzabranaPrijava()
    {
        int indeks = dgvPrijave.CurrentRow?.Index ?? -1;
        if (indeks < 0 || indeks >= prijave.Count)
        {
            MessageBox.Show("Izaberite prijavu iz tabele.", "Obaveštenje",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
        return prijave[indeks];
    }

    // Brza provera na klijentu; server svejedno proverava rok
    private bool MozeDaSeMenja(Prijava prijava)
    {
        if (prijava.Status == StatusPrijave.UObradi)
            return true;

        MessageBox.Show("Prijava se može izmeniti ili otkazati najkasnije 48h pre starta trke.",
            "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }
}
