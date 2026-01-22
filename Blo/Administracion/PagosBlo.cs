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
   public class PagosBlo : GenericBlo<PAT_EXAMENES>, IPagosBlo
   {
       private IPagosDao _pagosDao;
       
          public PagosBlo(IPagosDao pagosDao)
          : base(pagosDao)
          {
              _pagosDao =pagosDao;
          }
        public IQueryable<dynamic> GetPagosCliente(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _pagosDao.GetPagosCliente(out total, page, limit, sortBy, direction, searchString);
        }
        public IQueryable<dynamic> GetPagosAseguradora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _pagosDao.GetPagosAseguradora(out total, page, limit, sortBy, direction, searchString);
        }
   }
}
