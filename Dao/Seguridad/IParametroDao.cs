using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Seguridad
{
    public interface IParametroDao : IGenericDao<SEG_PARAMETRO>
    {
        /// <summary>
        /// Obtiene un objeto de tipo SEG_PARAMETRO
        /// </summary>
        /// <param name="codigo">codigo para identificar el parametro</param>
        /// <returns>objeto</returns>
        SEG_PARAMETRO GetParametroByCodigo(string codigo);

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
        IQueryable<dynamic> GetParametros(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);

    }
}
