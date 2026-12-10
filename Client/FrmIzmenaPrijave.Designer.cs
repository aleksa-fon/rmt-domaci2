namespace Client;

partial class FrmIzmenaPrijave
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
        lblTrka = new Label();
        cmbTrka = new ComboBox();
        lblMajica = new Label();
        cmbMajica = new ComboBox();
        btnSacuvaj = new Button();
        btnOdustani = new Button();
        SuspendLayout();
        // 
        // lblTrka
        // 
        lblTrka.AutoSize = true;
        lblTrka.Location = new Point(12, 18);
        lblTrka.Name = "lblTrka";
        lblTrka.TabIndex = 0;
        lblTrka.Text = "Trka:";
        // 
        // cmbTrka
        // 
        cmbTrka.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrka.FormattingEnabled = true;
        cmbTrka.Location = new Point(142, 15);
        cmbTrka.Name = "cmbTrka";
        cmbTrka.Size = new Size(230, 23);
        cmbTrka.TabIndex = 1;
        // 
        // lblMajica
        // 
        lblMajica.AutoSize = true;
        lblMajica.Location = new Point(12, 49);
        lblMajica.Name = "lblMajica";
        lblMajica.TabIndex = 2;
        lblMajica.Text = "Veličina majice:";
        // 
        // cmbMajica
        // 
        cmbMajica.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMajica.FormattingEnabled = true;
        cmbMajica.Location = new Point(142, 46);
        cmbMajica.Name = "cmbMajica";
        cmbMajica.Size = new Size(230, 23);
        cmbMajica.TabIndex = 3;
        // 
        // btnSacuvaj
        // 
        btnSacuvaj.Location = new Point(172, 85);
        btnSacuvaj.Name = "btnSacuvaj";
        btnSacuvaj.Size = new Size(96, 30);
        btnSacuvaj.TabIndex = 4;
        btnSacuvaj.Text = "Sačuvaj";
        btnSacuvaj.UseVisualStyleBackColor = true;
        btnSacuvaj.Click += btnSacuvaj_Click;
        // 
        // btnOdustani
        // 
        btnOdustani.DialogResult = DialogResult.Cancel;
        btnOdustani.Location = new Point(276, 85);
        btnOdustani.Name = "btnOdustani";
        btnOdustani.Size = new Size(96, 30);
        btnOdustani.TabIndex = 5;
        btnOdustani.Text = "Odustani";
        btnOdustani.UseVisualStyleBackColor = true;
        // 
        // FrmIzmenaPrijave
        // 
        AcceptButton = btnSacuvaj;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnOdustani;
        ClientSize = new Size(384, 127);
        Controls.Add(btnOdustani);
        Controls.Add(btnSacuvaj);
        Controls.Add(cmbMajica);
        Controls.Add(lblMajica);
        Controls.Add(cmbTrka);
        Controls.Add(lblTrka);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmIzmenaPrijave";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Izmena prijave";
        Load += FrmIzmenaPrijave_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTrka;
    private ComboBox cmbTrka;
    private Label lblMajica;
    private ComboBox cmbMajica;
    private Button btnSacuvaj;
    private Button btnOdustani;
}
