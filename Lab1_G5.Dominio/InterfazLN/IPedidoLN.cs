using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;
using Lab1_G5.Utilitarios;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface IPedidoLN
    {

        Respuesta<int> Insertar(TPedido clase);
        Respuesta<int> Modificar(TPedido clase);
        Respuesta<bool> Eliminar(TPedido pedido);
        Respuesta<IEnumerable<TPedido>> Obtener(TPedido clase);
        Respuesta<TPedido> Buscar(TPedido clase);
        Respuesta<IEnumerable<TPedido>> Listar();
    }
}
