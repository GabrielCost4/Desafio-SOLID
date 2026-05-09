using SOLID.ISP.Solucao.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.ISP.Solucao.Models
{
    internal class Impressora :IImprimir
    {
        // Aqui a Impressora está usando apenas a função de imprimir, sem precisar implementar outras funções que não são necessárias para ela.
        public void Imprimir()
        {
            Console.WriteLine("Imprimindo...");
        }
    }
}
