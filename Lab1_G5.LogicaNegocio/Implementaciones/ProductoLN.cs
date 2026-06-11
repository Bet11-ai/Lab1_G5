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
    public class ProductoLN : IProductoLN
    {
        private IUnidadTrabajoEF _unidadDeTrabajo { get; set; }
        private ILogger<ProductoLN> _logger { get; }
        private readonly IMapper _mapper;

        public ProductoLN(IUnidadTrabajoEF unidadTrabajo, ILogger<ProductoLN> logger, IMapper mapper)
        {
            _unidadDeTrabajo = unidadTrabajo;
            _logger = logger;
            _mapper = mapper;
        }

        public ProductoLN() { }

        public Respuesta<int> Insertar(TProducto producto)
        {
            Respuesta<int> resultado = new Respuesta<int>();

            try
            {
                var objDatos = _unidadDeTrabajo.TProducto.ObtenerEntidad(y => y.ProductoId == producto.ProductoId);

                if (objDatos.ValorRetorno == null)
                {
                    var entidad = _mapper.Map<Producto>(producto);
                    _unidadDeTrabajo.TProducto.Insertar(entidad);
                    resultado.ValorRetorno = _unidadDeTrabajo.Completar();
                }
                else
                {
                    resultado.ValorRetorno = -1;
                    resultado.strMensajeRespuesta = "El producto ya se encuentra registrado";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al insertar.", ex);
                resultado.lpError("Error al insertar. " + ex.Message);
            }

            return resultado;
        }

        public Respuesta<int> Modificar(TProducto producto) { throw new NotImplementedException(); }
        public Respuesta<bool> Eliminar(TProducto producto) { throw new NotImplementedException(); }
        public Respuesta<IEnumerable<TProducto>> Obtener(TProducto producto) { throw new NotImplementedException(); }
        public Respuesta<TProducto> Buscar(TProducto producto) { throw new NotImplementedException(); }

        public Respuesta<IEnumerable<TProducto>> Listar()
        {
            Respuesta<IEnumerable<TProducto>> resultado = new Respuesta<IEnumerable<TProducto>>();

            try
            {
                var resp = _unidadDeTrabajo.TProducto.Listar();
                resultado.ValorRetorno = _mapper.Map<IEnumerable<TProducto>>(resp.ValorRetorno);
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