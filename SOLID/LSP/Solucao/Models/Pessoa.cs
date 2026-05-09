using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP.Solucao.Models
{
    internal class Atleta : Pessoa
    {
        public string Treino { get; set; }

        public override bool Descansar()
        {
            /*
               A pessoa pode descnsar, então o método Descansar() retorna true, indicando que a pessoa e o atleta pode descansar.
             */
            return true;
        }
    }
}
