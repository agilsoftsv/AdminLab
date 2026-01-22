using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Administracion;

namespace Blo.Administracion
{
   public class HospitalesBlo : GenericBlo<ADM_HOSPITALES>, IHospitalesBlo
   {
       private IHospitalesDao _hospitalesDao;
       
          public HospitalesBlo(IHospitalesDao hospitalesDao)
          : base(hospitalesDao)
          {
              _hospitalesDao =hospitalesDao;
          }
        public List<ADM_HOSPITALES> GetCod(string codigo)
        {
            List<ADM_HOSPITALES> lista = new List<ADM_HOSPITALES>();

            try
            {
                lista = _hospitalesDao.GetCod(codigo);
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de codigos de Hospital", e);
            }

            return lista;
        }
        /// <summary>
        /// Metodo que permite obtener una lista de pacientes pendientes.
        /// Ademas realiza la paginación de los datos, permite buscar por 
        /// todas las columnas.
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de oficios</returns>
        public IQueryable<dynamic> GetHospitales(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _hospitalesDao.GetHospitales(out total, page, limit, sortBy, direction, searchString);
        }
    }
}
