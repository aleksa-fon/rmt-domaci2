namespace Client;

partial class FrmPrijava
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpLicniPodaci = new GroupBox();
        lblIme = new Label();
        txtIme = new TextBox();
        lblPrezime = new Label();
        txtPrezime = new TextBox();
        lblJmbg = new Label();
        txtJmbg = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        grpTrka = new GroupBox();
        lblTrka = new Label();
        cmbTrka = new ComboBox();
        lblMajica = new Label();
        cmbMajica = new ComboBox();
        lblPaket = new Label();
        cmbPaket = new ComboBox();
        btnPrijavi = new Button();
        btnOdustani = new Button();
        grpLicniPodaci.SuspendLayout();
        grpTrka.SuspendLayout();
        SuspendLayout();
        // 
        // grpLicniPodaci
        // 
        grpLicniPodaci.Controls.Add(lblIme);
        grpLicniPodaci.Controls.Add(txtIme);
        grpLicniPodaci.Controls.Add(lblPrezime);
        grpLicniPodaci.Controls.Add(txtPrezime);
        grpLicniPodaci.Controls.Add(lblJmbg);
        grpLicniPodaci.Controls.Add(txtJmbg);
        grpLicniPodaci.Controls.Add(lblEmail);
        grpLicniPodaci.Controls.Add(txtEmail);
        grpLicniPodaci.Location = new Point(12, 12);
        grpLicniPodaci.Name = "grpLicniPodaci";
        grpLicniPodaci.Size = new Size(360, 150);
        grpLicniPodaci.TabIndex = 0;
        grpLicniPodaci.TabStop = false;
        grpLicniPodaci.Text = "Lični podaci";
        // 
        // lblIme
        // 
        lblIme.AutoSize = true;
        lblIme.Location = new Point(16, 28);
        lblIme.Name = "lblIme";
        lblIme.TabIndex = 0;
        lblIme.Text = "Ime:";
        // 
        // txtIme
        // 
        txtIme.Location = new Point(110, 25);
        txtIme.Name = "txtIme";
        txtIme.Size = new Size(230, 23);
        txtIme.TabIndex = 1;
        // 
        // lblPrezime
        // 
        lblPrezime.AutoSize = true;
        lblPrezime.Location = new Point(16, 57);
        lblPrezime.Name = "lblPrezime";
        lblPrezime.TabIndex = 2;
        lblPrezime.Text = "Prezime:";
        // 
        // txtPrezime
        // 
        txtPrezime.Location = new Point(110, 54);
        txtPrezime.Name = "txtPrezime";
        txtPrezime.Size = new Size(230, 23);
        txtPrezime.TabIndex = 3;
        // 
        // lblJmbg
        // 
        lblJmbg.AutoSize = true;
        lblJmbg.Location = new Point(16, 86);
        lblJmbg.Name = "lblJmbg";
        lblJmbg.TabIndex = 4;
        lblJmbg.Text = "JMBG:";
        // 
        // txtJmbg
        // 
        txtJmbg.MaxLength = 13;
        txtJmbg.Location = new Point(110, 83);
        txtJmbg.Name = "txtJmbg";
        txtJmbg.Size = new Size(230, 23);
        txtJmbg.TabIndex = 5;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(16, 115);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 6;
        lblEmail.Text = "E-mail:";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(110, 112);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(230, 23);
        txtEmail.TabIndex = 7;
        // 
        // grpTrka
        // 
        grpTrka.Controls.Add(lblTrka);
        grpTrka.Controls.Add(cmbTrka);
        grpTrka.Controls.Add(lblMajica);
        grpTrka.Controls.Add(cmbMajica);
        grpTrka.Controls.Add(lblPaket);
        grpTrka.Controls.Add(cmbPaket);
        grpTrka.Location = new Point(12, 170);
        grpTrka.Name = "grpTrka";
        grpTrka.Size = new Size(360, 120);
        grpTrka.TabIndex = 1;
        grpTrka.TabStop = false;
        grpTrka.Text = "Trka";
        // 
        // lblTrka
        // 
        lblTrka.AutoSize = true;
        lblTrka.Location = new Point(16, 28);
        lblTrka.Name = "lblTrka";
        lblTrka.TabIndex = 0;
        lblTrka.Text = "Trka:";
        // 
        // cmbTrka
        // 
        cmbTrka.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrka.FormattingEnabled = true;
        cmbTrka.Location = new Point(110, 25);
        cmbTrka.Name = "cmbTrka";
        cmbTrka.Size = new Size(230, 23);
        cmbTrka.TabIndex = 1;
        // 
        // lblMajica
        // 
        lblMajica.AutoSize = true;
        lblMajica.Location = new Point(16, 57);
        lblMajica.Name = "lblMajica";
        lblMajica.TabIndex = 2;
        lblMajica.Text = "Veličina majice:";
        // 
        // cmbMajica
        // 
        cmbMajica.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMajica.FormattingEnabled = true;
        cmbMajica.Location = new Point(110, 54);
        cmbMajica.Name = "cmbMajica";
        cmbMajica.Size = new Size(230, 23);
        cmbMajica.TabIndex = 3;
        // 
        // lblPaket
        // 
        lblPaket.AutoSize = true;
        lblPaket.Location = new Point(16, 86);
        lblPaket.Name = "lblPaket";
        lblPaket.TabIndex = 4;
        lblPaket.Text = "Startni paket:";
        // 
        // cmbPaket
        // 
        cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaket.FormattingEnabled = true;
        cmbPaket.Location = new Point(110, 83);
        cmbPaket.Name = "cmbPaket";
        cmbPaket.Size = new Size(230, 23);
        cmbPaket.TabIndex = 5;
        // 
        // btnPrijavi
        // 
        btnPrijavi.Location = new Point(172, 300);
        btnPrijavi.Name = "btnPrijavi";
        btnPrijavi.Size = new Size(96, 30);
        btnPrijavi.TabIndex = 2;
        btnPrijavi.Text = "Prijavi se";
        btnPrijavi.UseVisualStyleBackColor = true;
        btnPrijavi.Click += btnPrijavi_Click;
        // 
        // btnOdustani
        // 
        btnOdustani.DialogResult = DialogResult.Cancel;
        btnOdustani.Location = new Point(276, 300);
        btnOdustani.Name = "btnOdustani";
        btnOdustani.Size = new Size(96, 30);
        btnOdustani.TabIndex = 3;
        btnOdustani.Text = "Odustani";
        btnOdustani.UseVisualStyleBackColor = true;
        // 
        // FrmPrijava
        // 
        AcceptButton = btnPrijavi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnOdustani;
        ClientSize = new Size(384, 342);
        Controls.Add(btnOdustani);
        Controls.Add(btnPrijavi);
        Controls.Add(grpTrka);
        Controls.Add(grpLicniPodaci);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmPrijava";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Prijava na trku";
        Load += FrmPrijava_Load;
        grpLicniPodaci.ResumeLayout(false);
        grpLicniPodaci.PerformLayout();
        grpTrka.ResumeLayout(false);
        grpTrka.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpLicniPodaci;
    private Label lblIme;
    private TextBox txtIme;
    private Label lblPrezime;
    private TextBox txtPrezime;
    private Label lblJmbg;
    private TextBox txtJmbg;
    private Label lblEmail;
    private TextBox txtEmail;
    private GroupBox grpTrka;
    private Label lblTrka;
    private ComboBox cmbTrka;
    private Label lblMajica;
    private ComboBox cmbMajica;
    private Label lblPaket;
    private ComboBox cmbPaket;
    private Button btnPrijavi;
    private Button btnOdustani;
}
