namespace Client;

partial class FrmSlobodnaMesta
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
        dgvTrke = new DataGridView();
        btnOsvezi = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvTrke).BeginInit();
        SuspendLayout();
        // 
        // dgvTrke
        // 
        dgvTrke.AllowUserToAddRows = false;
        dgvTrke.AllowUserToDeleteRows = false;
        dgvTrke.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvTrke.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTrke.Location = new Point(12, 12);
        dgvTrke.MultiSelect = false;
        dgvTrke.Name = "dgvTrke";
        dgvTrke.ReadOnly = true;
        dgvTrke.RowHeadersVisible = false;
        dgvTrke.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTrke.Size = new Size(640, 160);
        dgvTrke.TabIndex = 0;
        // 
        // btnOsvezi
        // 
        btnOsvezi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOsvezi.Location = new Point(12, 184);
        btnOsvezi.Name = "btnOsvezi";
        btnOsvezi.Size = new Size(120, 30);
        btnOsvezi.TabIndex = 1;
        btnOsvezi.Text = "Osveži";
        btnOsvezi.UseVisualStyleBackColor = true;
        btnOsvezi.Click += btnOsvezi_Click;
        // 
        // FrmSlobodnaMesta
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(664, 226);
        Controls.Add(btnOsvezi);
        Controls.Add(dgvTrke);
        MinimizeBox = false;
        Name = "FrmSlobodnaMesta";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Slobodna mesta";
        Load += FrmSlobodnaMesta_Load;
        ((System.ComponentModel.ISupportInitialize)dgvTrke).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DataGridView dgvTrke;
    private Button btnOsvezi;
}
