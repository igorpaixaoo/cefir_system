namespace cefir_system;

partial class CefirSystemForm
{
    private Button btnCadastrar;
    private Button btnConsultar;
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
        this.StartPosition = FormStartPosition.CenterScreen;
        btnCadastrar = new Button();
        btnConsultar = new Button();
        SuspendLayout();
        // 
        // btnCadastrar
        // 
        btnCadastrar.Cursor = Cursors.Hand;
        btnCadastrar.Location = new Point(260, 244);
        btnCadastrar.Name = "btnCadastrar";
        btnCadastrar.Size = new Size(96, 36);
        btnCadastrar.TabIndex = 0;
        btnCadastrar.Text = "Cadastro";
        btnCadastrar.UseVisualStyleBackColor = true;
        btnCadastrar.Click += btnCadastrar_Click;
        // 
        // btnConsultar
        // 
        btnConsultar.Cursor = Cursors.Hand;
        btnConsultar.Location = new Point(384, 244);
        btnConsultar.Name = "btnConsultar";
        btnConsultar.Size = new Size(87, 36);
        btnConsultar.TabIndex = 1;
        btnConsultar.Text = "Consultar";
        btnConsultar.UseVisualStyleBackColor = true;
        btnConsultar.Click += btnConstular_Click;
        // 
        // CefirSystemForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(776, 506);
        Controls.Add(btnCadastrar);
        Controls.Add(btnConsultar);
        Name = "CefirSystemForm";
        Text = "CefirSystem";
        ResumeLayout(false);
    }

    #endregion
}
