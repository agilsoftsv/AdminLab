using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Administracion
{
    public interface IHospitalesBlo : IGenericBlo<ADM_HOSPITALES>
    {
        List<ADM_HOSPITALES> GetCod(string codigo);

        /// <summary>
        /// Metodo que permite obtener una lista de Hospitales.
        /// Ademas realiza la paginación de los datos, permite buscar por 
        /// todas las columnas.
        /// </summary>
        /// <param name="total">Total de registros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de registros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de oficios</returns>
        IQueryable<dynamic> GetHospitales(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
    }
}
