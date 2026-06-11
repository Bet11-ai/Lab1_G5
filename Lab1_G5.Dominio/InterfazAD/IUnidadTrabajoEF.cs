using Lab1_G5.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_G5.Dominio.InterfazAD
{
    public interface IUnidadTrabajoEF
    {
        IRepositorioAD<Categorium> TCategoria { get; }
        IRepositorioAD<Producto> TProducto { get; }
        IRepositorioAD<Cliente> TCliente { get; }
        IRepositorioAD<Pedido> TPedido { get; }
        IRepositorioAD<DetallesPedido> TDetallePedido { get; }


        IRepositorioAD<SegPantalla> TSegPantalla { get; }
        IRepositorioAD<SegPerfil> TSegPerfil { get; }
        IRepositorioAD<SegPerfilXpantalla> TSegPerfilXpantalla { get; }
        IRepositorioAD<SegUsuario> TSegUsuario { get; }
        IRepositorioAD<TipoCedula> TTipoCedula { get; }

        int Completar();

        void CompletarTran();

        void EmpezarTransaccion();

        void Rollback();

        void CerrarConexion();
    }
}
