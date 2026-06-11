using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface IUsuarioLN
    {
        Respuesta<int> Insertar(TSegUsuario clase);
        Respuesta<int> Modificar(TSegUsuario clase);
        Respuesta<bool> Eliminar(TSegUsuario pedido);
        Respuesta<IEnumerable<TSegUsuario>> Obtener(TSegUsuario clase);
        Respuesta<TSegUsuario> Buscar(TSegUsuario clase);
        Respuesta<IEnumerable<TSegUsuario>> Listar();
    }
}
