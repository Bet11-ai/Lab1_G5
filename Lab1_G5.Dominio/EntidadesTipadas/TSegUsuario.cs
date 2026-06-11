using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.EntidadesTipadas
{
    public class TSegUsuario
    {
        public string StrUsuario { get; set; } = null!;

        public string StrCedulaUsuario { get; set; } = null!;

        public int IntTipoCedula { get; set; }

        public string StrNombre { get; set; } = null!;

        public string StrApellidos { get; set; } = null!;

        public string StrDireccion { get; set; } = null!;

        public int IntCodigoPerfil { get; set; }

        public string StrClave { get; set; } = null!;

        public DateTime DtmFechaActualizacion { get; set; }

    }
}
