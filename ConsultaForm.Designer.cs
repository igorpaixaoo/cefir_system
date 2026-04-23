namespace cefir_system;

partial class ConsultaForm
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
    /// 
    private Button btnConsultar;
    private TextBox textBox1;
    private MaskedTextBox textCpf;
    private Label label1;
    private Label label2;
    private void InitializeComponent()
    {
        btnConsultar = new Button();
        textBox1 = new TextBox();
        label1 = new Label();
        label2 = new Label();
        textCpf = new MaskedTextBox();
        comboBox1 = new ComboBox();
        labelCredenciais = new Label();
        btnVoltar = new Button();
        SuspendLayout();
        // 
        // btnConsultar
        // 
        btnConsultar.Font = new Font("Segoe UI", 11F);
        btnConsultar.Location = new Point(313, 323);
        btnConsultar.Name = "btnConsultar";
        btnConsultar.Size = new Size(94, 35);
        btnConsultar.TabIndex = 0;
        btnConsultar.Text = "Consultar";
        btnConsultar.UseVisualStyleBackColor = true;
        btnConsultar.Click += btnConsultar_Click;
        // 
        // textBox1
        // 
        textBox1.Location = new Point(174, 146);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(233, 23);
        textBox1.TabIndex = 1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(174, 126);
        label1.Name = "label1";
        label1.Size = new Size(97, 15);
        label1.TabIndex = 2;
        label1.Text = "Nome completo:";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(174, 179);
        label2.Name = "label2";
        label2.Size = new Size(31, 15);
        label2.TabIndex = 4;
        label2.Text = "CPF:";
        // 
        // textCpf
        // 
        textCpf.Location = new Point(174, 195);
        textCpf.Mask = "000,000,000-00";
        textCpf.Name = "textCpf";
        textCpf.Size = new Size(233, 23);
        textCpf.TabIndex = 5;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "Selecione", 2023, 2024, 2025, 2026 });
        comboBox1.Location = new Point(463, 146);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new Size(84, 23);
        comboBox1.TabIndex = 6;
        // 
        // labelCredenciais
        // 
        labelCredenciais.AutoSize = true;
        labelCredenciais.Location = new Point(446, 195);
        labelCredenciais.Name = "labelCredenciais";
        labelCredenciais.Size = new Size(0, 15);
        labelCredenciais.TabIndex = 7;
        // 
        // btnVoltar
        // 
        btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnVoltar.Location = new Point(12, 12);
        btnVoltar.Name = "btnVoltar";
        btnVoltar.Size = new Size(43, 34);
        btnVoltar.TabIndex = 8;
        btnVoltar.Text = "<-";
        btnVoltar.UseVisualStyleBackColor = true;
        btnVoltar.Click += btnVoltar_Click;
        // 
        // ConsultaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(776, 506);
        Controls.Add(btnVoltar);
        Controls.Add(labelCredenciais);
        Controls.Add(comboBox1);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(textCpf);
        Controls.Add(textBox1);
        Controls.Add(btnConsultar);
        Name = "ConsultaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CefirSystem";
        Load += ConsultaForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    public String GetNome()
    {
        return textBox1.Text;
    }

    public String GetCpf()
    {
        return textCpf.Text;
    }

    #endregion

    private ComboBox comboBox1;
    private Label labelCredenciais;
    private Button btnVoltar;
}
