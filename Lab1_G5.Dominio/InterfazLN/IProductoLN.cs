using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface IProductoLN
    {
        Respuesta<int> Insertar(TProducto clase);
        Respuesta<int> Modificar(TProducto clase);
        Respuesta<bool> Eliminar(TProducto pedido);
        Respuesta<IEnumerable<TProducto>> Obtener(TProducto clase);
        Respuesta<TProducto> Buscar(TProducto clase);
        Respuesta<IEnumerable<TProducto>> Listar();
    }
}
