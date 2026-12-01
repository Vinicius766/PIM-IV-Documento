using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM_Nutricao.Models
{
    public class Cliente
    {
        public string CPF { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Telefone { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public string ObjetivoNutricional { get; private set; }

        public Cliente(string cpf, string nome, string email, string telefone,
            DateTime dataNascimento, string objetivoNutricional)
        {
            if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
            {
                throw new ArgumentException("O CPF deve conter 11 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do cliente e obrigatorio.");
            }

            CPF = cpf;
            Nome = nome;
            Email = email;
            Telefone = telefone;
            DataNascimento = dataNascimento;
            ObjetivoNutricional = objetivoNutricional;

        }
    }
}
