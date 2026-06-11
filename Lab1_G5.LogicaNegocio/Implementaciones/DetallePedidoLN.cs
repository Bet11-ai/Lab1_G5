using AutoMapper;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazAD;
using Lab1_G5.Dominio.InterfazLN;
using Lab1_G5.Utilitarios;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Lab1_G5.LogicaNegocio.Implementaciones
{
    public class DetallePedidoLN : IDetallePedidoLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }
        private ILogger<DetallePedidoLN> _logger { get; }
        private readonly IMapper _mapper;

        public DetallePedidoLN(IUnidadTrabajoEF unidadTrabajo, ILogger<DetallePedidoLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public DetallePedidoLN() { }

        public Respuesta<int> Insertar(TDetallesPedido detalle)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TDetallePedido.ObtenerEntidad(y => y.DetalleId == detalle.DetalleId);

                if (objDatos.ValorRetorno == null)
                {
                    var entidad = _mapper.Map<DetallesPedido>(detalle);
                    _unidadDeTrabajo.TDetallePedido.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El detalle del pedido ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar.", ex);
                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TDetallesPedido detalle) { throw new NotImplementedException(); }
        public Respuesta<bool> Eliminar(TDetallesPedido detalle) { throw new NotImplementedException(); }
        public Respuesta<IEnumerable<TDetallesPedido>> Obtener(TDetallesPedido detalle) { throw new NotImplementedException(); }
        public Respuesta<TDetallesPedido> Buscar(TDetallesPedido detalle) { throw new NotImplementedException(); }

        public Respuesta<IEnumerable<TDetallesPedido>> Listar()
        {
            Respuesta<IEnumerable<TDetallesPedido>> resultado = new Respuesta<IEnumerable<TDetallesPedido>>();

            try
            {
                var resp = _unidadDeTrabajo.TDetallePedido.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TDetallesPedido>>(resp.ValorRetorno);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al obtener el listado.", ex);
                resultado.lpError("Error al obtener el listado. " + ex.Message);
            }

            return resultado;
        }
    }
}