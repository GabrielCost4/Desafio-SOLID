using SOLID.OCP.Solucao.Models.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.OCP.Solucao.Models
{
    internal class SistemaPagamento
    {
        // O sistema de pagamento é aberto para extensão, ou seja, podemos adicionar novas formas de pagamento sem modificar o código antigo
        public void RealizarPagamento(IFormaDePagamento formaPagamento)
            {
                formaPagamento.Pagar();
            }
        }
    }
