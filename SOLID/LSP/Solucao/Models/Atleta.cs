using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP.Solucao.Models
{
    public abstract class Pessoa 
    {
        public string Nome { get; set; }
        public abstract bool Descansar();
    }
}
