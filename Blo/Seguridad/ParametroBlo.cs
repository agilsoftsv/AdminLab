using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Dao.Seguridad;
using System.Reflection;

namespace Blo.Seguridad
{
    public class ParametroBlo : GenericBlo<SEG_PARAMETRO>, IParametroBlo
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private IParametroDao _parametroDao;

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        public ParametroBlo(IParametroDao parametroDao)
            : base(parametroDao)
        {
            _parametroDao = parametroDao;
        }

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
                lista = _parametroDao.GetParametroByCodigo(codigo);
            }
            catch (Exception e)
            {
                _parametroDao.ErrorMensaje(e.Message,
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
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
                return _parametroDao.GetParametros(out total, page, limit, sortBy, direction, searchString);
            }
            catch (Exception e)
            {
                ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("Error al obtener el listado de parametros");
            }
        }
    }
}
