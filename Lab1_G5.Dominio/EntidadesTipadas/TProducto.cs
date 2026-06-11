using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.EntidadesTipadas
{
    public class TProducto
    {

        public string ProductoId { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int CategoriaId { get; set; }
    }
}
