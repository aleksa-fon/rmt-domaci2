namespace Client;

public partial class FrmSlobodnaMesta : Form
{
    public FrmSlobodnaMesta()
    {
        InitializeComponent();
    }

    private void FrmSlobodnaMesta_Load(object sender, EventArgs e) => Ucitaj();

    private void btnOsvezi_Click(object sender, EventArgs e) => Ucitaj();

    private void Ucitaj()
    {
        try
        {
            dgvTrke.DataSource = ClientController.Instanca.VratiSlobodnaMesta()
                .Select(m => new
                {
                    Trka = m.Trka.Naziv,
                    Start = m.Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm"),
                    Mesta = $"{m.SlobodnaMesta} / {m.Trka.BrojMesta}",
                    VipMesta = $"{m.SlobodnaVipMesta} / {m.Trka.BrojVipMesta}",
                    Prijave = m.PrijaveOtvorene ? "Otvorene" : "Zatvorene"
                })
                .ToList();

            dgvTrke.Columns["Mesta"]!.HeaderText = "Slobodna mesta";
            dgvTrke.Columns["VipMesta"]!.HeaderText = "Slobodna VIP mesta";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is KomunikacijaIzuzetak)
                Close();
        }
    }
}
