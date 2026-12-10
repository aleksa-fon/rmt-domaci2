namespace Client;

partial class FrmGlavna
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
        lblPoruka = new Label();
        lblKorisnik = new Label();
        flpOpcije = new FlowLayoutPanel();
        btnPovezi = new Button();
        SuspendLayout();
        // 
        // lblPoruka
        // 
        lblPoruka.AutoSize = true;
        lblPoruka.Location = new Point(12, 12);
        lblPoruka.Name = "lblPoruka";
        lblPoruka.Size = new Size(129, 15);
        lblPoruka.TabIndex = 0;
        lblPoruka.Text = "Povezivanje na server...";
        // 
        // lblKorisnik
        // 
        lblKorisnik.AutoSize = true;
        lblKorisnik.Location = new Point(12, 36);
        lblKorisnik.Name = "lblKorisnik";
        lblKorisnik.TabIndex = 3;
        // 
        // flpOpcije
        // 
        flpOpcije.AutoScroll = true;
        flpOpcije.FlowDirection = FlowDirection.TopDown;
        flpOpcije.Location = new Point(12, 64);
        flpOpcije.Name = "flpOpcije";
        flpOpcije.Size = new Size(296, 300);
        flpOpcije.TabIndex = 1;
        flpOpcije.WrapContents = false;
        // 
        // btnPovezi
        // 
        btnPovezi.Location = new Point(12, 376);
        btnPovezi.Name = "btnPovezi";
        btnPovezi.Size = new Size(280, 36);
        btnPovezi.TabIndex = 2;
        btnPovezi.Text = "Poveži se ponovo";
        btnPovezi.UseVisualStyleBackColor = true;
        btnPovezi.Visible = false;
        btnPovezi.Click += btnPovezi_Click;
        // 
        // FrmGlavna
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 424);
        Controls.Add(btnPovezi);
        Controls.Add(flpOpcije);
        Controls.Add(lblKorisnik);
        Controls.Add(lblPoruka);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FrmGlavna";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Beogradski maraton 2027";
        FormClosing += FrmGlavna_FormClosing;
        Load += FrmGlavna_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblPoruka;
    private Label lblKorisnik;
    private FlowLayoutPanel flpOpcije;
    private Button btnPovezi;
}
