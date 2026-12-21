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
        if (!ProveriUnos())
        {
            return;
        }

        RegistracijaDto podaci = new RegistracijaDto();
        podaci.Username = txtUsername.Text.Trim();
        podaci.Password = txtPassword.Text;
        podaci.Ime = txtIme.Text.Trim();
        podaci.Prezime = txtPrezime.Text.Trim();
        podaci.JMBG = txtJmbg.Text.Trim();
        podaci.Email = txtEmail.Text.Trim();

        try
        {
            Communication.Instance.Registruj(podaci);
            MessageBox.Show("Registracija je uspešna. Sada se možete prijaviti na sistem.");
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Registracija nije uspela");
            if (!Communication.Instance.Povezan)
            {
                Close();
            }
        }
    }

    private bool ProveriUnos()
    {
        string greske = "";

        if (txtUsername.Text.Trim().Length < 3)
        {
            greske += "Korisničko ime mora imati najmanje 3 karaktera.\n";
        }
        if (txtPassword.Text.Length < 6)
        {
            greske += "Šifra mora imati najmanje 6 karaktera.\n";
        }
        if (txtPassword.Text != txtPotvrda.Text)
        {
            greske += "Šifre se ne poklapaju.\n";
        }
        if (txtIme.Text.Trim() == "" || txtPrezime.Text.Trim() == "")
        {
            greske += "Ime i prezime su obavezni.\n";
        }
        if (!JmbgValidator.JeValidan(txtJmbg.Text.Trim()))
        {
            greske += "JMBG nije ispravan.\n";
        }
        if (!EmailValidator.JeValidan(txtEmail.Text.Trim()))
        {
            greske += "E-mail adresa nije ispravna.\n";
        }

        if (greske != "")
        {
            MessageBox.Show(greske, "Neispravan unos");
            return false;
        }
        return true;
    }
}
