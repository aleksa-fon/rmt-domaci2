namespace Server;

partial class FrmServer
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
        btnPokreni = new Button();
        btnZaustavi = new Button();
        lblStatus = new Label();
        lstLog = new ListBox();
        SuspendLayout();
        // 
        // btnPokreni
        // 
        btnPokreni.Location = new Point(12, 12);
        btnPokreni.Name = "btnPokreni";
        btnPokreni.Size = new Size(140, 32);
        btnPokreni.TabIndex = 0;
        btnPokreni.Text = "Pokreni server";
        btnPokreni.UseVisualStyleBackColor = true;
        btnPokreni.Click += btnPokreni_Click;
        // 
        // btnZaustavi
        // 
        btnZaustavi.Location = new Point(158, 12);
        btnZaustavi.Name = "btnZaustavi";
        btnZaustavi.Size = new Size(140, 32);
        btnZaustavi.TabIndex = 1;
        btnZaustavi.Text = "Zaustavi server";
        btnZaustavi.UseVisualStyleBackColor = true;
        btnZaustavi.Click += btnZaustavi_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(316, 20);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(122, 15);
        lblStatus.TabIndex = 2;
        lblStatus.Text = "Server nije pokrenut";
        // 
        // lstLog
        // 
        lstLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstLog.FormattingEnabled = true;
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(12, 56);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(560, 293);
        lstLog.TabIndex = 3;
        // 
        // FrmServer
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(584, 361);
        Controls.Add(lstLog);
        Controls.Add(lblStatus);
        Controls.Add(btnZaustavi);
        Controls.Add(btnPokreni);
        MinimumSize = new Size(500, 300);
        Name = "FrmServer";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Beogradski maraton 2027 - Server";
        FormClosing += FrmServer_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnPokreni;
    private Button btnZaustavi;
    private Label lblStatus;
    private ListBox lstLog;
}
