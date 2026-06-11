using AutoMapper;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazAD;
using Lab1_G5.Dominio.InterfazLN;
using Lab1_G5.Utilitarios;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lab1_G5.LogicaNegocio.Implementaciones
{
    public class PedidoLN : IPedidoLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }
        private ILogger<PedidoLN> _logger { get; }
        private readonly IMapper _mapper;

        public PedidoLN(IUnidadTrabajoEF unidadTrabajo, ILogger<PedidoLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public PedidoLN() { }

        public Respuesta<int> Insertar(TPedido pedido)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TPedido.ObtenerEntidad(y => y.PedidoId == pedido.PedidoId);

                if (objDatos.ValorRetorno == null)
                {
                    pedido.FechaPedido = DateTime.Now;

                    var entidad = _mapper.Map<Pedido>(pedido);
                    _unidadDeTrabajo.TPedido.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El pedido ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Error al insertar.",
                    MethodBase.GetCurrentMethod().DeclaringType.Name,
                    MethodBase.GetCurrentMethod().Name,
                    "Error al insertar.",
                    ex.Message);

                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TPedido pedido)
        {
            throw new NotImplementedException();
        }

        public Respuesta<bool> Eliminar(TPedido pedido)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TPedido>> Obtener(TPedido pedido)
        {
            throw new NotImplementedException();
        }

        public Respuesta<TPedido> Buscar(TPedido pedido)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TPedido>> Listar()
        {
            Respuesta<IEnumerable<TPedido>> resultado = new Respuesta<IEnumerable<TPedido>>();

            try
            {
                var resp = _unidadDeTrabajo.TPedido.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TPedido>>(resp.ValorRetorno);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Error al obtener el listado.",
                    MethodBase.GetCurrentMethod().DeclaringType.Name,
                    MethodBase.GetCurrentMethod().Name,
                    "Error al obtener el listado.",
                    ex.Message);

                resultado.lpError("Error al obtener el listado. " + ex.Message);
            }

            return resultado;
        }
    }
}