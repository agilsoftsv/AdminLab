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
   public class PaisesBlo : GenericBlo<ADM_CAT_PAISES>, IPaisesBlo
   {
       private IPaisesDao _paisesDao;
       
          public PaisesBlo(IPaisesDao paisesDao)
          : base(paisesDao)
          {
              _paisesDao =paisesDao;
          }
   }
}
