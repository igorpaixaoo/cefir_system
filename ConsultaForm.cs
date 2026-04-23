namespace cefir_system;

public partial class ConsultaForm : Form
{
    public ConsultaForm()
    {
        InitializeComponent();
    }

    private void btnCadastrar_Click(object sender, EventArgs e)
    {
        CadastroForm cadastroForm = new CadastroForm();
        cadastroForm.Show();

        this.Hide();
    }

    private void btnConsultar_Click(object sender, EventArgs e)
    {
        Consulta c = new Consulta(this.GetNome(), this.GetCpf());
        this.labelCredenciais.Text = c.GetCredenciais();
        c.Consultar();
    }

    private void ConsultaForm_Load(object sender, EventArgs e)
    {
        
    }

    private void btnVoltar_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
