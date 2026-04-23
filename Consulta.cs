using System;
using System.Collections.Generic;
using System.Text;

namespace cefir_system
{
    class Consulta
    {
        private string nomeCompleto;
        private string cpf;
        private string credenciais;
        private int YEAR = DateTime.Now.Year;

        public Consulta(string nomeCompleto, string cpf)
        {
            this.nomeCompleto = nomeCompleto;
            this.cpf = cpf;
        }

        public void Consultar()
        {
            string dir = $"G:\\Meu Drive\\Medições de Terras\\{YEAR}\\{nomeCompleto} - {cpf}";
            DirectoryInfo directoryInfo = new DirectoryInfo(dir);
            if (directoryInfo.Exists)
            {
                MessageBox.Show("Esse usuário existe!");

                FileInfo fileCredenciais = new FileInfo(directoryInfo.FullName + "\\doc");
                SetCredenciais(File.ReadAllText(fileCredenciais.FullName + "\\credenciais.txt"));
            }
            else MessageBox.Show("Não existe o usuário");

        }

        public void SetCredenciais(string credenciais)
        {
            this.credenciais = credenciais;
        }

        public string GetCredenciais()
        {
            return this.credenciais;
        }
    }
}
