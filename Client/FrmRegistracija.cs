using Common.Dto;
using Common.Validation;

namespace Client;

public partial class FrmRegistracija : Form
{
    public FrmRegistracija()
    {
        InitializeComponent();
    }

    private void btnRegistruj_Click(object sender, EventArgs e)
    {
        string? greska = ValidirajUnos();
        if (greska != null)
        {
            MessageBox.Show(greska, "Neispravan unos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var podaci = new RegistracijaDto
        {
            Username = txtUsername.Text.Trim(),
            Password = txtPassword.Text,
            Ime = txtIme.Text.Trim(),
            Prezime = txtPrezime.Text.Trim(),
            JMBG = txtJmbg.Text.Trim(),
            Email = txtEmail.Text.Trim()
        };

        try
        {
            ClientController.Instanca.Registruj(podaci);
            MessageBox.Show("Registracija je uspešna. Sada se možete prijaviti na sistem.", "Uspešna registracija",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Registracija nije uspela", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }

    private string? ValidirajUnos()
    {
        var greske = new List<string>();

        if (txtUsername.Text.Trim().Length < 3) greske.Add("Korisničko ime mora imati najmanje 3 karaktera.");
        if (txtPassword.Text.Length < 6) greske.Add("Šifra mora imati najmanje 6 karaktera.");
        if (txtPassword.Text != txtPotvrda.Text) greske.Add("Šifre se ne poklapaju.");
        if (string.IsNullOrWhiteSpace(txtIme.Text)) greske.Add("Ime je obavezno.");
        if (string.IsNullOrWhiteSpace(txtPrezime.Text)) greske.Add("Prezime je obavezno.");
        if (!JmbgValidator.JeValidan(txtJmbg.Text.Trim())) greske.Add("JMBG nije ispravan.");
        if (!EmailValidator.JeValidan(txtEmail.Text.Trim())) greske.Add("E-mail adresa nije ispravna.");

        return greske.Count == 0 ? null : string.Join(Environment.NewLine, greske);
    }
}
