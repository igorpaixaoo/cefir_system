using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace cefir_system
{
    public class Cadastro
    {
        private char[] chars = {
            'a', 'b', 'c', 'd', 
            'e', 'f', 'g', 'h', 
            'i', 'j', 'k', 'l', 
            'm', 'n', 'o', 'p', 
            'q', 'r', 's', 't', 
            'u', 'v', 'w', 'x', 
            'y', 'z'
        };
        private int[] numbers = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        private char[] charsEspecial = { '@', '#', '%', '&'};
        private int YEAR = DateTime.Now.Year;

        public void Cadastrar(string nome, string cpf, string sobrenome)
        {
            string login;
            string senha;
            login = $".{nome.ToLower()}{YEAR}";
            Random random = new Random();

            //caracteres da senha (1-8)
            char sc1 = charsEspecial[random.Next(charsEspecial.Length)];
            char sc2 = char.Parse(numbers[random.Next(numbers.Length)].ToString());
            char sc3 = chars[random.Next(chars.Length)];
            char sc4 = char.Parse(numbers[random.Next(numbers.Length)].ToString());
            char sc5 = chars[random.Next(chars.Length)];
            char sc6 = chars[random.Next(chars.Length)];
            char sc7 = char.Parse(numbers[random.Next(numbers.Length)].ToString());
            char sc8 = chars[random.Next(chars.Length)];

            senha = sc1.ToString() + sc2.ToString() + 
                sc3.ToString() + sc4.ToString() + 
                sc5.ToString() + sc6.ToString().ToUpper() + 
                sc7.ToString() + sc8.ToString().ToUpper();

            DirectoryInfo dir = new DirectoryInfo($"G:\\Meu Drive\\Medições de Terras\\{YEAR}\\{nome} {sobrenome} - {cpf}\\doc");
            if (!dir.Exists)
            {
                dir.Create();
                FileInfo file = new FileInfo($"{dir.FullName}\\credenciais.txt");
                file.Create().Close();

                File.WriteAllText(file.FullName, $"login SEIA: {login}\nsenha SEIA: {senha}");
                MessageBox.Show("Cadastrado com sucesso!");
            }
            else MessageBox.Show("Usuário já cadastrado");

        }
    }
}
