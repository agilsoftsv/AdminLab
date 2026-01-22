using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Blo.Seguridad
{
    public interface IBitacoraBlo : IGenericBlo<SEG_LOG_AUDITORIA>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="total"></param>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="sortBy"></param>
        /// <param name="direction"></param>
        /// <param name="searchString"></param>
        /// <returns></returns>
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
