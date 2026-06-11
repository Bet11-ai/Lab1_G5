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
    public class ClienteLN : IClienteLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }
        private ILogger<ClienteLN> _logger { get; }
        private readonly IMapper _mapper;

        public ClienteLN(IUnidadTrabajoEF unidadTrabajo, ILogger<ClienteLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public ClienteLN() { }

        public Respuesta<int> Insertar(TCliente cliente)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TCliente.ObtenerEntidad(y => y.ClienteId == cliente.ClienteId);

                if (objDatos.ValorRetorno == null)
                {
                    var entidad = _mapper.Map<Cliente>(cliente);
                    _unidadDeTrabajo.TCliente.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El cliente ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar.", ex);
                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TCliente cliente) { throw new NotImplementedException(); }
        public Respuesta<bool> Eliminar(TCliente cliente) { throw new NotImplementedException(); }
        public Respuesta<IEnumerable<TCliente>> Obtener(TCliente cliente) { throw new NotImplementedException(); }
        public Respuesta<TCliente> Buscar(TCliente cliente) { throw new NotImplementedException(); }

        public Respuesta<IEnumerable<TCliente>> Listar()
        {
            Respuesta<IEnumerable<TCliente>> resultado = new Respuesta<IEnumerable<TCliente>>();

            try
            {
                var resp = _unidadDeTrabajo.TCliente.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TCliente>>(resp.ValorRetorno);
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