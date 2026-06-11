using AutoMapper;

using Lab1_G5.Dominio.EntidadesTipadas;
using Lab1_G5.Dominio.Entidades;
using Lab1_G5.Dominio.InterfazAD;
using Lab1_G5.Dominio.InterfazLN;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Lab1_G5.Utilitarios;

namespace Lab1_G5.LogicaNegocio.Implementaciones
{
    public class CategoriaLN : ICategoriaLN


    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }

        private ILogger<CategoriaLN> _logger { get; }

        private readonly IMapper _mapper;

        public CategoriaLN(IUnidadTrabajoEF unidadTrabajo, ILogger<CategoriaLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public CategoriaLN()
        {
        }

        public Respuesta<int> Insertar(TCategorium Categoria)
        {
            Respuesta<int> resultado = new Respuesta<int>();
            try
            {
                var objDatos = _unidadDeTrabajo.TCategoria.ObtenerEntidad(y => y.CategoriaId ==
                Categoria.CategoriaId);
                if (objDatos.ValorRetorno == null)
                {

                    var Cat = _mapper.Map<Categorium>(Categoria);


                    _unidadDeTrabajo.TCategoria.Insertar(Cat);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El cliente ya se encuentra Registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                     "Error al obtener el listado.",
                     MethodBase.GetCurrentMethod().DeclaringType.Name,
                     MethodBase.GetCurrentMethod().Name,
                     "Error al obtener el listado.",
                     ex.Message);

                // Se regresa el mensaje correspondiente
                resultado.lpError("Error al obtener el listado." + ex.Message);
            }
            return resultado;
        }



        public Respuesta<int> Modificar(TCategorium clase)
        {
            throw new NotImplementedException();
        }




        public Respuesta<bool> Eliminar(TCategorium pedido)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TCategorium>> Obtener(TCategorium clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<TCategorium> Buscar(TCategorium clase)
        {
            throw new NotImplementedException();
        }

        public Respuesta<IEnumerable<TCategorium>> Listar()
        {
            Respuesta<IEnumerable<TCategorium>> resultado = new Respuesta<IEnumerable<TCategorium>>();
            try
            {
                var resp = _unidadDeTrabajo.TCliente.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TCategorium>>(resp.ValorRetorno);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                     "Error al obtener el listado.",
                     MethodBase.GetCurrentMethod().DeclaringType.Name,
                     MethodBase.GetCurrentMethod().Name,
                     "Error al obtener el listado.",
                     ex.Message);

                // Se regresa el mensaje correspondiente
                resultado.lpError("Error al obtener el listado." + ex.Message);
            }
            return resultado;
        }
    }
}
