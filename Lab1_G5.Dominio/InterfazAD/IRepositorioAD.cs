using Lab1_G5.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Lab1_G5.Dominio.InterfazAD
{
    public interface IRepositorioAD<TEntity> where TEntity : class
    {

        Respuesta<TEntity> Insertar(TEntity objEntidad);

        Respuesta<TEntity> Modificar(TEntity objEntidad);

        Respuesta<bool> Eliminar(TEntity objEntidad);

        Respuesta<IEnumerable<TEntity>> Listar(List<string>? objIncludes = null);

        Respuesta<IEnumerable<TEntity>> Buscar(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);

        Respuesta<TEntity> ObtenerEntidad(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);

        Respuesta<int?> Contar(Expression<Func<TEntity, bool>> objPredicado, List<string>? objIncludes = null);
    }
}
