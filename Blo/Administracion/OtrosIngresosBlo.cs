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
   public class OtrosIngresosBlo : GenericBlo<ADM_OTROS_INGRESOS>, IOtrosIngresosBlo
   {
       private IOtrosIngresosDao _otrosIngresosDao;
       
          public OtrosIngresosBlo(IOtrosIngresosDao otrosIngresosDao)
          : base(otrosIngresosDao)
          {
              _otrosIngresosDao =otrosIngresosDao;
          }
   }
}
