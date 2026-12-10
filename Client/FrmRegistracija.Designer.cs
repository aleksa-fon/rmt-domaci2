namespace Client;

partial class FrmRegistracija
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
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPotvrda = new Label();
        txtPotvrda = new TextBox();
        lblIme = new Label();
        txtIme = new TextBox();
        lblPrezime = new Label();
        txtPrezime = new TextBox();
        lblJmbg = new Label();
        txtJmbg = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        btnRegistruj = new Button();
        btnOdustani = new Button();
        SuspendLayout();
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(12, 18);
        lblUsername.Name = "lblUsername";
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Korisničko ime:";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(142, 15);
        txtUsername.MaxLength = 50;
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(230, 23);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(12, 49);
        lblPassword.Name = "lblPassword";
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Šifra:";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(142, 46);
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(230, 23);
        txtPassword.TabIndex = 3;
        // 
        // lblPotvrda
        // 
        lblPotvrda.AutoSize = true;
        lblPotvrda.Location = new Point(12, 80);
        lblPotvrda.Name = "lblPotvrda";
        lblPotvrda.TabIndex = 4;
        lblPotvrda.Text = "Ponovljena šifra:";
        // 
        // txtPotvrda
        // 
        txtPotvrda.Location = new Point(142, 77);
        txtPotvrda.UseSystemPasswordChar = true;
        txtPotvrda.Name = "txtPotvrda";
        txtPotvrda.Size = new Size(230, 23);
        txtPotvrda.TabIndex = 5;
        // 
        // lblIme
        // 
        lblIme.AutoSize = true;
        lblIme.Location = new Point(12, 111);
        lblIme.Name = "lblIme";
        lblIme.TabIndex = 6;
        lblIme.Text = "Ime:";
        // 
        // txtIme
        // 
        txtIme.Location = new Point(142, 108);
        txtIme.Name = "txtIme";
        txtIme.Size = new Size(230, 23);
        txtIme.TabIndex = 7;
        // 
        // lblPrezime
        // 
        lblPrezime.AutoSize = true;
        lblPrezime.Location = new Point(12, 142);
        lblPrezime.Name = "lblPrezime";
        lblPrezime.TabIndex = 8;
        lblPrezime.Text = "Prezime:";
        // 
        // txtPrezime
        // 
        txtPrezime.Location = new Point(142, 139);
        txtPrezime.Name = "txtPrezime";
        txtPrezime.Size = new Size(230, 23);
        txtPrezime.TabIndex = 9;
        // 
        // lblJmbg
        // 
        lblJmbg.AutoSize = true;
        lblJmbg.Location = new Point(12, 173);
        lblJmbg.Name = "lblJmbg";
        lblJmbg.TabIndex = 10;
        lblJmbg.Text = "JMBG:";
        // 
        // txtJmbg
        // 
        txtJmbg.Location = new Point(142, 170);
        txtJmbg.MaxLength = 13;
        txtJmbg.Name = "txtJmbg";
        txtJmbg.Size = new Size(230, 23);
        txtJmbg.TabIndex = 11;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(12, 204);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 12;
        lblEmail.Text = "E-mail:";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(142, 201);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(230, 23);
        txtEmail.TabIndex = 13;
        // 
        // btnRegistruj
        // 
        btnRegistruj.Location = new Point(172, 240);
        btnRegistruj.Name = "btnRegistruj";
        btnRegistruj.Size = new Size(96, 30);
        btnRegistruj.TabIndex = 14;
        btnRegistruj.Text = "Registruj se";
        btnRegistruj.UseVisualStyleBackColor = true;
        btnRegistruj.Click += btnRegistruj_Click;
        // 
        // btnOdustani
        // 
        btnOdustani.DialogResult = DialogResult.Cancel;
        btnOdustani.Location = new Point(276, 240);
        btnOdustani.Name = "btnOdustani";
        btnOdustani.Size = new Size(96, 30);
        btnOdustani.TabIndex = 15;
        btnOdustani.Text = "Odustani";
        btnOdustani.UseVisualStyleBackColor = true;
        // 
        // FrmRegistracija
        // 
        AcceptButton = btnRegistruj;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnOdustani;
        ClientSize = new Size(384, 282);
        Controls.Add(btnOdustani);
        Controls.Add(btnRegistruj);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(txtJmbg);
        Controls.Add(lblJmbg);
        Controls.Add(txtPrezime);
        Controls.Add(lblPrezime);
        Controls.Add(txtIme);
        Controls.Add(lblIme);
        Controls.Add(txtPotvrda);
        Controls.Add(lblPotvrda);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmRegistracija";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Registracija";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblPotvrda;
    private TextBox txtPotvrda;
    private Label lblIme;
    private TextBox txtIme;
    private Label lblPrezime;
    private TextBox txtPrezime;
    private Label lblJmbg;
    private TextBox txtJmbg;
    private Label lblEmail;
    private TextBox txtEmail;
    private Button btnRegistruj;
    private Button btnOdustani;
}
