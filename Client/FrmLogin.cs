using Common.Dto;

namespace Client;

public partial class FrmLogin : Form
{
    public FrmLogin()
    {
        InitializeComponent();
    }

    private void btnPrijavi_Click(object sender, EventArgs e)
    {
        if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
        {
            MessageBox.Show("Unesite korisničko ime i šifru.");
            return;
        }

        LoginDto podaci = new LoginDto();
        podaci.Username = txtUsername.Text.Trim();
        podaci.Password = txtPassword.Text;

        try
        {
            Communication.Instance.Login(podaci);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Prijavljivanje nije uspelo");
            txtPassword.Clear();
            if (!Communication.Instance.Povezan)
            {
                Close();
            }
        }
    }
}
