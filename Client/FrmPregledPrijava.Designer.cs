namespace Client;

partial class FrmPregledPrijava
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
        grpPretraga = new GroupBox();
        lblJmbg = new Label();
        txtJmbg = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        btnPretrazi = new Button();
        dgvPrijave = new DataGridView();
        btnIzmeni = new Button();
        btnOtkazi = new Button();
        grpPretraga.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPrijave).BeginInit();
        SuspendLayout();
        // 
        // grpPretraga
        // 
        grpPretraga.Controls.Add(lblJmbg);
        grpPretraga.Controls.Add(txtJmbg);
        grpPretraga.Controls.Add(lblEmail);
        grpPretraga.Controls.Add(txtEmail);
        grpPretraga.Controls.Add(btnPretrazi);
        grpPretraga.Location = new Point(12, 12);
        grpPretraga.Name = "grpPretraga";
        grpPretraga.Size = new Size(760, 60);
        grpPretraga.TabIndex = 0;
        grpPretraga.TabStop = false;
        grpPretraga.Text = "Pretraga";
        // 
        // lblJmbg
        // 
        lblJmbg.AutoSize = true;
        lblJmbg.Location = new Point(16, 27);
        lblJmbg.Name = "lblJmbg";
        lblJmbg.TabIndex = 0;
        lblJmbg.Text = "JMBG:";
        // 
        // txtJmbg
        // 
        txtJmbg.Location = new Point(70, 24);
        txtJmbg.MaxLength = 13;
        txtJmbg.Name = "txtJmbg";
        txtJmbg.Size = new Size(160, 23);
        txtJmbg.TabIndex = 1;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(250, 27);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 2;
        lblEmail.Text = "E-mail:";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(310, 24);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(260, 23);
        txtEmail.TabIndex = 3;
        // 
        // btnPretrazi
        // 
        btnPretrazi.Location = new Point(590, 22);
        btnPretrazi.Name = "btnPretrazi";
        btnPretrazi.Size = new Size(120, 27);
        btnPretrazi.TabIndex = 4;
        btnPretrazi.Text = "Pretraži";
        btnPretrazi.UseVisualStyleBackColor = true;
        btnPretrazi.Click += btnPretrazi_Click;
        // 
        // dgvPrijave
        // 
        dgvPrijave.AllowUserToAddRows = false;
        dgvPrijave.AllowUserToDeleteRows = false;
        dgvPrijave.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPrijave.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPrijave.Location = new Point(12, 84);
        dgvPrijave.MultiSelect = false;
        dgvPrijave.Name = "dgvPrijave";
        dgvPrijave.ReadOnly = true;
        dgvPrijave.RowHeadersVisible = false;
        dgvPrijave.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPrijave.Size = new Size(760, 220);
        dgvPrijave.TabIndex = 1;
        // 
        // btnIzmeni
        // 
        btnIzmeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnIzmeni.Location = new Point(12, 316);
        btnIzmeni.Name = "btnIzmeni";
        btnIzmeni.Size = new Size(140, 30);
        btnIzmeni.TabIndex = 2;
        btnIzmeni.Text = "Izmeni prijavu";
        btnIzmeni.UseVisualStyleBackColor = true;
        btnIzmeni.Visible = false;
        btnIzmeni.Click += btnIzmeni_Click;
        // 
        // btnOtkazi
        // 
        btnOtkazi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOtkazi.Location = new Point(160, 316);
        btnOtkazi.Name = "btnOtkazi";
        btnOtkazi.Size = new Size(140, 30);
        btnOtkazi.TabIndex = 3;
        btnOtkazi.Text = "Otkaži prijavu";
        btnOtkazi.UseVisualStyleBackColor = true;
        btnOtkazi.Visible = false;
        btnOtkazi.Click += btnOtkazi_Click;
        // 
        // FrmPregledPrijava
        // 
        AcceptButton = btnPretrazi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 358);
        Controls.Add(btnOtkazi);
        Controls.Add(btnIzmeni);
        Controls.Add(dgvPrijave);
        Controls.Add(grpPretraga);
        MinimizeBox = false;
        Name = "FrmPregledPrijava";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Pregled prijava";
        Load += FrmPregledPrijava_Load;
        grpPretraga.ResumeLayout(false);
        grpPretraga.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPrijave).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpPretraga;
    private Label lblJmbg;
    private TextBox txtJmbg;
    private Label lblEmail;
    private TextBox txtEmail;
    private Button btnPretrazi;
    private DataGridView dgvPrijave;
    private Button btnIzmeni;
    private Button btnOtkazi;
}
