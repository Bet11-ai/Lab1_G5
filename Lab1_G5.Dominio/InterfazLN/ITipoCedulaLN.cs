using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface ITipoCedulaNL
    {
        Respuesta<int> Insertar(TSegPantalla clase);
        Respuesta<int> Modificar(TSegPantalla clase);
        Respuesta<bool> Eliminar(TSegPantalla pedido);
        Respuesta<IEnumerable<TSegPantalla>> Obtener(TSegPantalla clase);
        Respuesta<TSegPantalla> Buscar(TSegPantalla clase);
        Respuesta<IEnumerable<TSegPantalla>> Listar();
    }
}
