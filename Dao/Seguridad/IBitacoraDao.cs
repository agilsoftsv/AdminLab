using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Seguridad
{
    public interface IBitacoraDao : IGenericDao<SEG_LOG_AUDITORIA>
    {
        /// <summary>
        /// Metodo que permite obtener una lista de de PEP's.
        /// Ademas realiza la paginación de los datos, permite buscar por varios campos de un PEP
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de PEP's</returns>
        IQueryable<dynamic> GetBitacora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);

        /// <summary>
        /// Metodo para obtener el listado de bitacoras filtrados por un rango de fecha y un top que es el limite de registros a obtener
        /// </summary>
        /// <param name="fechaIni"></param>
        /// <param name="fechaFin"></param>
        /// <param name="top"></param>
        /// <returns></returns>
        List<SEG_LOG_AUDITORIA> GetBitacoraByfecha(DateTime fechaIni, DateTime fechaFin, int top);


    }
}
