using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface IClienteLN
    {

        Respuesta<int> Insertar(TCliente clase);
        Respuesta<int> Modificar(TCliente clase);
        Respuesta<bool> Eliminar(TCliente pedido);
        Respuesta<IEnumerable<TCliente>> Obtener(TCliente clase);
        Respuesta<TCliente> Buscar(TCliente clase);
        Respuesta<IEnumerable<TCliente>> Listar();
    }
}
