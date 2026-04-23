namespace cefir_system;

public partial class CefirSystemForm : Form
{
    public CefirSystemForm()
    {
        InitializeComponent();
    }
    //botão cadastrar
    private void btnCadastrar_Click(object sender, EventArgs e)
    {
        CadastroForm cadastroForm = new CadastroForm();
        cadastroForm.Show();

        this.Hide();
    }

    private void btnConstular_Click(object sender, EventArgs e)
    {
        // janela constula
        new ConsultaForm().Show();
        this.Hide();
    }
}
