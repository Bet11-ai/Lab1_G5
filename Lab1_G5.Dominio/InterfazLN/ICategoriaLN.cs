using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface ICategoriaLN

    {

        Respuesta<int> Insertar(TCategorium clase);
        Respuesta<int> Modificar(TCategorium clase);
        Respuesta<bool> Eliminar(TCategorium pedido);
        Respuesta<IEnumerable<TCategorium>> Obtener(TCategorium clase);
        Respuesta<TCategorium> Buscar(TCategorium clase);
        Respuesta<IEnumerable<TCategorium>> Listar();




    }
}
