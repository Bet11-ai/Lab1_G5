using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.EntidadesTipadas
{
    public class TPedido
    {
        public int PedidoId { get; set; }

        public int ClienteId { get; set; }

        public DateTime? FechaPedido { get; set; }

        public decimal? Total { get; set; }

    }
}
