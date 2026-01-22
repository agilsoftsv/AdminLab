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
   public class EgresosBlo : GenericBlo<ADM_EGRESOS>, IEgresosBlo
   {
       private IEgresosDao _egresosDao;
       
          public EgresosBlo(IEgresosDao egresosDao)
          : base(egresosDao)
          {
              _egresosDao =egresosDao;
          }
   }
}
