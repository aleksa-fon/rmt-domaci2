using Common.Dto;

namespace Client;

public partial class FrmSlobodnaMesta : Form
{
    public FrmSlobodnaMesta()
    {
        InitializeComponent();

        dgvTrke.Columns.Add("Trka", "Trka");
        dgvTrke.Columns.Add("Start", "Start");
        dgvTrke.Columns.Add("Mesta", "Slobodna mesta");
        dgvTrke.Columns.Add("VipMesta", "Slobodna VIP mesta");
        dgvTrke.Columns.Add("Prijave", "Prijave");
    }

    private void FrmSlobodnaMesta_Load(object sender, EventArgs e)
    {
        Ucitaj();
    }

    private void btnOsvezi_Click(object sender, EventArgs e)
    {
        Ucitaj();
    }

    private void Ucitaj()
    {
        try
        {
            List<SlobodnaMestaDto> lista = Communication.Instance.VratiSlobodnaMesta();

            dgvTrke.Rows.Clear();
            foreach (SlobodnaMestaDto m in lista)
            {
                string prijave = m.PrijaveOtvorene ? "Otvorene" : "Zatvorene";
                dgvTrke.Rows.Add(
                    m.Trka.Naziv,
                    m.Trka.DatumVremeStarta.ToString("dd.MM.yyyy. HH:mm"),
                    m.SlobodnaMesta + " / " + m.Trka.BrojMesta,
                    m.SlobodnaVipMesta + " / " + m.Trka.BrojVipMesta,
                    prijave);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška");
            if (!Communication.Instance.Povezan)
            {
                Close();
            }
        }
    }
}
