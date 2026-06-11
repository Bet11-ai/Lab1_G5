using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.EntidadesTipadas
{
    public class TCliente
    {

        public int ClienteId { get; set; }

        public int TipoCedula { get; set; }

        public bool Activo { get; set; }

        public string Nombre { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Telefono { get; set; }

        public DateTime? FechaRegistro { get; set; }
    }
}
