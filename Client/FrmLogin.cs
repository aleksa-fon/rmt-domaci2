using Common.Dto;

namespace Client;

public partial class FrmLogin : Form
{
    // Opcije menija koje je server poslao posle uspešne prijave
    public List<string> Opcije { get; private set; } = [];

    public FrmLogin()
    {
        InitializeComponent();
    }

    private void btnPrijavi_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || txtPassword.Text.Length == 0)
        {
            MessageBox.Show("Unesite korisničko ime i šifru.", "Neispravan unos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Opcije = ClientController.Instanca.Login(new LoginDto
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            });
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Prijavljivanje nije uspelo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassword.Clear();
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }
}
