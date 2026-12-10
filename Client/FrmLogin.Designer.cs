namespace Client;

partial class FrmLogin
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
        btnPrijavi = new Button();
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
        // btnPrijavi
        // 
        btnPrijavi.Location = new Point(172, 85);
        btnPrijavi.Name = "btnPrijavi";
        btnPrijavi.Size = new Size(96, 30);
        btnPrijavi.TabIndex = 4;
        btnPrijavi.Text = "Prijavi se";
        btnPrijavi.UseVisualStyleBackColor = true;
        btnPrijavi.Click += btnPrijavi_Click;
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
        // FrmLogin
        // 
        AcceptButton = btnPrijavi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnOdustani;
        ClientSize = new Size(384, 127);
        Controls.Add(btnOdustani);
        Controls.Add(btnPrijavi);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Prijavljivanje na sistem";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnPrijavi;
    private Button btnOdustani;
}
