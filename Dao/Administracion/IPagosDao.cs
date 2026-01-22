using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Administracion
{
    public interface IPagosDao : IGenericDao<PAT_EXAMENES>
    {
        /// <summary>
        /// METODO PARA OBTENER PAGOS CLIENTE
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="sortBy"></param>
        /// <param name="idCliente"></param>
        /// <param name="direction"></param>
        /// <param name="estadoPago"></param>
        /// <param name="searchString"></param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <returns></returns>
        IQueryable<dynamic> GetPagosCliente(out int total, int? page, int? limit, string sortBy,  string direction, string searchString = null);

        /// <summary>
        /// METODO PARA OBTENER PAGOS ASEGURADORA
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="sortBy"></param>
        /// <param name="idCliente"></param>
        /// <param name="idAseguradora"></param>
        /// <param name="direction"></param>
        /// <param name="estadoPagoAseguradora"></param>
        /// <param name="searchString"></param>
        /// <param name="FECHA_INI_F"></param>
        /// <param name="FECHA_FIN_F"></param>
        /// <returns></returns>
        IQueryable<dynamic> GetPagosAseguradora(out int total, int? page, int? limit, string sortBy, string direction,  string searchString = null);
    }
}
