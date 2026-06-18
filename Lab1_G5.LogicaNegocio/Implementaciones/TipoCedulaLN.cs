using AutoMapper;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.InterfazAD;
using Lab1_G5.Utilitarios;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using Lab1_G5.Dominio.InterfazLN;

namespace Lab1_G5.LogicaNegocio.Implementaciones
{
    public class TipoCedulaLN : ITipoCedulaLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }
        private ILogger<TipoCedulaLN> _logger { get; }
        private readonly IMapper _mapper;

        public TipoCedulaLN(IUnidadTrabajoEF unidadTrabajo, ILogger<TipoCedulaLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public TipoCedulaLN() { }

        public Respuesta<int> Insertar(TTipoCedula tipoCedula)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TTipoCedula.ObtenerEntidad(
                    y => y.TipoCedula1 == tipoCedula.IntTipoCedula
                );

                if (objDatos.ValorRetorno == null)
                {
                    var entidad = _mapper.Map<TipoCedula>(tipoCedula);

                    _unidadDeTrabajo.TTipoCedula.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El tipo de cédula ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar.", ex);
                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TTipoCedula clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<bool> Eliminar(TTipoCedula clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TTipoCedula>> Obtener(TTipoCedula clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<TTipoCedula> Buscar(TTipoCedula clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TTipoCedula>> Listar()
        {
            Respuesta<IEnumerable<TTipoCedula>> resultado = new Respuesta<IEnumerable<TTipoCedula>>();

            try
            {
                var resp = _unidadDeTrabajo.TTipoCedula.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TTipoCedula>>(resp.ValorRetorno);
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