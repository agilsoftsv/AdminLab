using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Reflection;

namespace Dao.Seguridad
{
    public class ParametroDao : GenericDao<SEG_PARAMETRO>, IParametroDao
    {
        /// <summary>
        /// Obtiene un objeto de tipo SEG_PARAMETRO
        /// </summary>
        /// <param name="codigo">codigo para identificar el parametro</param>
        /// <returns>objeto</returns>
        public SEG_PARAMETRO GetParametroByCodigo(string codigo)
        {
            SEG_PARAMETRO lista = new SEG_PARAMETRO();
            try
            {
                lista = _SQLDBEntities.SEG_PARAMETRO
                    .Where(x => x.CODIGO == codigo)
                    .First();
            }
            catch (Exception ex)
            {
                ErrorMensaje(ex.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, ex);
            }
            return lista;
        }

        /// <summary>
        /// Metodo que permite obtener una lista de parametros del sistema.
        /// Ademas realiza la paginación de los datos, permite la busqueda
        /// en todos mostrados en el grid.
        /// </summary>
        /// <param name="total">Total de registros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de registros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de parametros</returns>
        public IQueryable<dynamic> GetParametros(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                List<SEG_PARAMETRO> lista = new List<SEG_PARAMETRO>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "CODIGO" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    lista = _SQLDBEntities.SEG_PARAMETRO.AsNoTracking()
                        .Where(x => (
                                  x.CODIGO + " " +
                                  x.DESCRIPCION + " " +
                                  x.VALOR
                                  ).ToUpper().Contains(searchString.Trim().ToUpper()))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.SEG_PARAMETRO.AsNoTracking()
                        .Where(x => (
                                  x.CODIGO + " " +
                                  x.DESCRIPCION + " " +
                                  x.VALOR
                                  ).ToUpper().Contains(searchString.Trim().ToUpper()))
                        .Count();
                }
                else
                {
                    lista = _SQLDBEntities.SEG_PARAMETRO.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.SEG_PARAMETRO.AsNoTracking()
                        .Count();
                }

                //Retornar lista a mostrar en grid
                var records = lista
                    .Select(x => new {
                        x.ID,
                        x.CODIGO,
                        x.DESCRIPCION,
                        x.VALOR
                    }).AsQueryable();

                return records;
            }
            catch (Exception e)
            {
                ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("Error al obtener el listado de parametros");
            }
        }
    }
}
