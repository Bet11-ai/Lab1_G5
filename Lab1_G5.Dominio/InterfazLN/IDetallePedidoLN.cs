using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface IDetallePedidoLN
    {

        Respuesta<int> Insertar(TDetallesPedido clase);
        Respuesta<int> Modificar(TDetallesPedido clase);
        Respuesta<bool> Eliminar(TDetallesPedido pedido);
        Respuesta<IEnumerable<TDetallesPedido>> Obtener(TDetallesPedido clase);
        Respuesta<TDetallesPedido> Buscar(TDetallesPedido clase);
        Respuesta<IEnumerable<TDetallesPedido>> Listar();
    }
}
