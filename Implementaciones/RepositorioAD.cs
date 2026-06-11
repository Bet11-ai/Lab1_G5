using Lab1_G5.Utilitarios;
using Lab1_G5.Dominio.InterfazAD;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Lab1_G5.accesoDatos.Implementaciones
{
    public class RepositorioAD<TEntity> : IRepositorioAD<TEntity> where TEntity : class
    {
        #region Atributos y Variables

        protected readonly DbContext _context;

        public RepositorioAD(DbContext context)
        {
            this._context = context;
        }

        #endregion


        #region Métodos Públicos

        public Respuesta<IEnumerable<TEntity>> Buscar(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Respuesta<IEnumerable<TEntity>> objRespuesta = new Respuesta<IEnumerable<TEntity>>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.ValorRetorno = objPreconsulta.Where(objPredicado).ToList();
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }

        public Respuesta<int?> Contar(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Respuesta<int?> objRespuesta = new Respuesta<int?>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.ValorRetorno = objPreconsulta.Where(objPredicado).Count();
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }

        public Respuesta<bool> Eliminar(TEntity objEntidad)
        {
            Respuesta<bool> objRespuesta = new Respuesta<bool>();
            try
            {
                _context.Entry(objEntidad).State = EntityState.Deleted;
                objRespuesta.ValorRetorno = true;
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = false;
            }
            return objRespuesta;
        }

        public Respuesta<TEntity> Insertar(TEntity objEntidad)
        {
            Respuesta<TEntity> objRespuesta = new Respuesta<TEntity>();
            try
            {
                _context.Set<TEntity>().Add(objEntidad);
                objRespuesta.ValorRetorno = objEntidad;
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }

        public Respuesta<IEnumerable<TEntity>> Listar(List<string>? objIncludes = null)
        {
            Respuesta<IEnumerable<TEntity>> objRespuesta = new Respuesta<IEnumerable<TEntity>>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }
                objRespuesta.ValorRetorno = objPreconsulta.ToList();
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }

        public Respuesta<TEntity> Modificar(TEntity objEntidad)
        {
            Respuesta<TEntity> objRespuesta = new Respuesta<TEntity>();
            try
            {
                _context.Set<TEntity>().Update(objEntidad);
                objRespuesta.ValorRetorno = objEntidad;
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }

        public Respuesta<TEntity> ObtenerEntidad(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null)
        {
            Respuesta<TEntity> objRespuesta = new Respuesta<TEntity>();
            try
            {
                IQueryable<TEntity> objPreconsulta = _context.Set<TEntity>();

                if (objIncludes != null)
                {
                    objIncludes.ForEach(x => objPreconsulta = objPreconsulta.Include(x));
                }

                objRespuesta.ValorRetorno = objPreconsulta.Where(objPredicado).FirstOrDefault();
            }
            catch (Exception ex)
            {
                objRespuesta.lpError(ex.Message);
                objRespuesta.ValorRetorno = null;
            }
            return objRespuesta;
        }


        #endregion

    }
}
