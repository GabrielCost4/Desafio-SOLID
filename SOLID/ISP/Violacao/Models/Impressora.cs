using SOLID.ISP.Violacao.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.ISP.Violacao.Models
{
    internal class Impressora : IAcoes
    {
        public void Imprimir()
        {
            // Implementação do método Imprimir, que é a única ação relevante para a classe Impressora.
        }

        public void Salvar() { 
        
        }

        public void EnviarEmail() {

        }
    }
}
