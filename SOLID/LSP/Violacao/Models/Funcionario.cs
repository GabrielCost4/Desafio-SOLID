using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP.Violacao.Models
{
    public abstract class Funcionario
    {
        public string Trabalho { get; set; }

        public abstract bool AssinarCarteira();
    }
}
