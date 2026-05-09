using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.OCP.Violacao
{
    internal class SistemaPagamento
    {
        // O sistema de pagamento é fechado para modificação, ou seja, para adicionar novas formas de pagamento, precisamos modificar o código antigo, o que viola o princípio OCP.
        public void RealizarPagamento(string formaPagamento)
        {
            if (formaPagamento == "Cartao")
            {
                Console.WriteLine("Pagamento realizado com cartão.");
            }
            else if (formaPagamento == "Boleto")
            {
                Console.WriteLine("Pagamento realizado com boleto.");
            }
            else if (formaPagamento == "PIX")
            {
                Console.WriteLine("Pagamento realizado com PIX.");
            }
            else if (formaPagamento == "Criptomoeda")
            {
                Console.WriteLine("Pagamento realizado com Criptomoeda.");
            }
            else
            {
                throw new NotSupportedException("Forma de pagamento inválida.");
            }
        }
    }
}
