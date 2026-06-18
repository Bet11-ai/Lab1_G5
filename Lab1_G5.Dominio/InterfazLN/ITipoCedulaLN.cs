using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.EntidadesTipadas;
using System.Collections.Generic;

namespace Lab1_G5.Dominio.InterfazLN
{
    public interface ITipoCedulaLN
    {
        Respuesta<int> Insertar(TTipoCedula clase);
        Respuesta<int> Modificar(TTipoCedula clase);
        Respuesta<bool> Eliminar(TTipoCedula pedido);
        Respuesta<IEnumerable<TTipoCedula>> Obtener(TTipoCedula clase);
        Respuesta<TTipoCedula> Buscar(TTipoCedula clase);
        Respuesta<IEnumerable<TTipoCedula>> Listar();
    }
}