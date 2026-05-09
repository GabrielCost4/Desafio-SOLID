using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP.Violacao.Models
{
    internal class Estagiario : Funcionario
    {
        public string Universidade { get; set; }

        public override bool AssinarCarteira()
        {
            /* 
            O estagiario trabalha, mas não tem carteira assinada, 
            então o método AssinarCarteira() retorna false, 
            indicando que a carteira não foi assinada.
             */
            return false;
        }

    }
}
