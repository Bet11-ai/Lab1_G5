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
    public class UsuarioLN : IUsuarioLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }

        private ILogger<UsuarioLN> _logger { get; }

        private readonly IMapper _mapper;

        public UsuarioLN(IUnidadTrabajoEF unidadTrabajo, ILogger<UsuarioLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public UsuarioLN()
        {
        }

        public Respuesta<int> Insertar(TSegUsuario usuario)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TSegUsuario.ObtenerEntidad(
                    y => y.Usuario == usuario.StrUsuario
                );

                if (objDatos.ValorRetorno == null)
                {
                    var entidad = _mapper.Map<SegUsuario>(usuario);

                    _unidadDeTrabajo.TSegUsuario.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El usuario ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar.", ex);
                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TSegUsuario usuario)
        {
            throw new NotImplementedException();
        }

        public Respuesta<bool> Eliminar(TSegUsuario usuario)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TSegUsuario>> Obtener(TSegUsuario usuario)
        {
            throw new NotImplementedException();
        }

        public Respuesta<TSegUsuario> Buscar(TSegUsuario usuario)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TSegUsuario>> Listar()
        {
            Respuesta<IEnumerable<TSegUsuario>> resultado =
                new Respuesta<IEnumerable<TSegUsuario>>();

            try
            {
                var resp = _unidadDeTrabajo.TSegUsuario.Listar();
                resultado.ValorRetorno =
                    _mapper.Map<IEnumerable<TSegUsuario>>(resp.ValorRetorno);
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