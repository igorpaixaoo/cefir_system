using System;
using System.Collections.Generic;
using System.Text;

namespace cefir_system
{
    class CadastroForm : Form
    {

        public CadastroForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            btnEnviar = new Button();
            textBox1 = new TextBox();
            textCpf = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            textSobrenome = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnEnviar
            // 
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.Font = new Font("Segoe UI", 12F);
            btnEnviar.Location = new Point(259, 339);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(98, 34);
            btnEnviar.TabIndex = 0;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += button1_Click;

            textBox1.Location = new Point(151, 118);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(190, 23);
            textBox1.TabIndex = 1;
 
            textCpf.Location = new Point(151, 180);
            textCpf.Mask = "000,000,000-00";
            textCpf.Name = "textCpf";
            textCpf.Size = new Size(190, 23);
            textCpf.TabIndex = 5;
 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(151, 100);
            label1.Name = "label1";
            label1.Size = new Size(49, 19);
            label1.TabIndex = 2;
            label1.Text = "Nome:";

            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(151, 157);
            label2.Name = "label2";
            label2.Size = new Size(36, 19);
            label2.TabIndex = 4;
            label2.Text = "CPF:";

            textSobrenome.Location = new Point(372, 118);
            textSobrenome.Name = "textSobrenome";
            textSobrenome.Size = new Size(172, 23);
            textSobrenome.TabIndex = 6;

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(372, 100);
            label3.Name = "label3";
            label3.Size = new Size(82, 19);
            label3.TabIndex = 7;
            label3.Text = "Sobrenome:";

            ClientSize = new Size(633, 463);
            Controls.Add(label3);
            Controls.Add(textSobrenome);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(textCpf);
            Controls.Add(btnEnviar);
            Name = "CadastroForm";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();

        }

        private TextBox textBox1;
        private MaskedTextBox textCpf;
        private Label label1;
        private Label label2;
        private TextBox textSobrenome;
        private Label label3;
        private Button btnEnviar;

        private void button1_Click(object sender, EventArgs e)
        {
            new Cadastro().Cadastrar(textBox1.Text, textCpf.Text, textSobrenome.Text);
            Application.Exit();
        }

    }
} 
