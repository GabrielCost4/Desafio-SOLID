using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.SRP.Violacao.Models
{
    internal class Cadastro
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Senha { get; set; }

        public void Validar()
        {
            // Lógica de validação do cadastro, para verificar se o email é válido, se a senha atende aos requisitos, etc.
        }

        public void ValidacaoEmail()
        {
            // Lógica de validação do email, para verificar se o formato é válido, se já existe no banco de dados, etc.
        }

        public void ValidacaoSenha()
        {
            // Lógica de validação da senha, para verificar se atende aos requisitos de segurança, se é forte o suficiente, etc.
        }

        public void ValidacaoTelefone()
        {
            // Lógica de validação do telefone, para verificar se o formato é válido, se já existe no banco de dados, etc.
        }
    }
}
