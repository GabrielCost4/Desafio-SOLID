using SOLID.OCP.Solucao.Models.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.OCP.Solucao.Models
{
    // Herda a interface IFormaDePagamento, implementando o método Pagar() para realizar o pagamento com criptomoeda.
    internal class Criptomoeda : IFormaDePagamento
    {
        public void Pagar()
        {
            Console.WriteLine("Pagamento realizado com criptomoeda.");
        }
    }
}
